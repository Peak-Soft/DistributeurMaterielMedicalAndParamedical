using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.Invoices.DTOs;
using DentalManager.Domain.Entities;
using DentalManager.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.Invoices.Commands;

public static class InvoiceCommands
{
    // ===== Validators =====
    public class CreateInvoiceValidator : AbstractValidator<CreateInvoiceCommand>
    {
        public CreateInvoiceValidator()
        {
            RuleFor(x => x.PatientId)
                .NotEmpty().WithMessage("Le patient est obligatoire");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("La date est obligatoire");

            RuleFor(x => x.DueDate)
                .NotEmpty().WithMessage("L'échéance est obligatoire")
                .GreaterThanOrEqualTo(x => x.Date).WithMessage("L'échéance doit être après la date");

            RuleFor(x => x.DiscountPercent)
                .InclusiveBetween(0, 1).WithMessage("La remise doit être entre 0% et 100%");

            RuleFor(x => x.Lines)
                .NotEmpty().WithMessage("Au moins une ligne est requise");

            RuleForEach(x => x.Lines).ChildRules(line =>
            {
                line.RuleFor(l => l.Quantity)
                    .GreaterThan(0).WithMessage("La quantité doit être positive");
                line.RuleFor(l => l.UnitPrice)
                    .GreaterThanOrEqualTo(0).WithMessage("Le prix unitaire doit être positif");
            });
        }
    }

    public class RecordPaymentValidator : AbstractValidator<RecordPaymentCommand>
    {
        public RecordPaymentValidator()
        {
            RuleFor(x => x.InvoiceId)
                .NotEmpty().WithMessage("La facture est obligatoire");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Le montant doit être positif");

            RuleFor(x => x.PaymentMethod)
                .IsInEnum().WithMessage("Méthode de paiement invalide");
        }
    }

    // ===== Create Handler =====
    public class CreateInvoiceHandler : IRequestHandler<CreateInvoiceCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICounterService _counterService;
        private readonly ICurrentUserService _currentUser;

        public CreateInvoiceHandler(
            IApplicationDbContext context,
            ICounterService counterService,
            ICurrentUserService currentUser)
        {
            _context = context;
            _counterService = counterService;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(CreateInvoiceCommand request, CancellationToken ct)
        {
            var patient = await _context.Patients.FindAsync(new object[] { request.PatientId }, ct);
            if (patient == null || patient.IsDeleted)
                return Result<Guid>.Failure("Patient introuvable");

            var invoiceNumber = await _counterService.GetNextNumberAsync("INV", ct);

            var invoice = new Invoice
            {
                InvoiceNumber = invoiceNumber,
                PatientId = request.PatientId,
                ConsultationId = request.ConsultationId,
                Date = request.Date,
                DueDate = request.DueDate,
                Status = InvoiceStatus.Draft,
                DiscountPercent = request.DiscountPercent,
                Notes = request.Notes,
                TenantId = _currentUser.TenantId ?? Guid.Empty
            };

            _context.Invoices.Add(invoice);

            foreach (var line in request.Lines)
            {
                var invoiceLine = new InvoiceLine
                {
                    InvoiceId = invoice.Id,
                    StockItemId = line.StockItemId,
                    ActId = line.ActId,
                    Description = line.Description,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    VatRate = line.VatRate,
                    TenantId = invoice.TenantId
                };
                _context.InvoiceLines.Add(invoiceLine);

                // Deduct from stock if stock item
                if (line.StockItemId.HasValue)
                {
                    var stockItem = await _context.StockItems.FindAsync(new object[] { line.StockItemId.Value }, ct);
                    if (stockItem != null && !stockItem.IsDeleted)
                    {
                        stockItem.CurrentStock -= (int)line.Quantity;

                        var movement = new StockMovement
                        {
                            StockItemId = line.StockItemId.Value,
                            MovementType = StockMovementType.Sale,
                            Quantity = -(int)line.Quantity,
                            Reference = invoiceNumber,
                            UnitPrice = line.UnitPrice,
                            TenantId = invoice.TenantId
                        };
                        _context.StockMovements.Add(movement);
                    }
                }
            }

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            // Calculate totals
            invoice.CalculateTotals();
            await _context.SaveChangesAsync(ct);

            return Result<Guid>.Success(invoice.Id);
        }
    }

    // ===== Validate Handler =====
    public class ValidateInvoiceHandler : IRequestHandler<ValidateInvoiceCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public ValidateInvoiceHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(ValidateInvoiceCommand request, CancellationToken ct)
        {
            var invoice = await _context.Invoices
                .Include(x => x.Lines)
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (invoice == null)
                return Result<Guid>.Failure("Facture introuvable");

            if (invoice.Status != InvoiceStatus.Draft)
                return Result<Guid>.Failure("Seules les factures en brouillon peuvent être validées");

            invoice.Status = InvoiceStatus.Validated;
            invoice.CalculateTotals();

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(invoice.Id);
        }
    }

    // ===== Cancel Handler =====
    public class CancelInvoiceHandler : IRequestHandler<CancelInvoiceCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public CancelInvoiceHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<bool>> Handle(CancelInvoiceCommand request, CancellationToken ct)
        {
            var invoice = await _context.Invoices
                .Include(x => x.Lines)
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (invoice == null)
                return Result<bool>.Failure("Facture introuvable");

            if (invoice.Status == InvoiceStatus.Cancelled)
                return Result<bool>.Failure("Facture déjà annulée");

            if (invoice.AmountPaid > 0)
                return Result<bool>.Failure("Impossible d'annuler une facture avec des paiements");

            invoice.Status = InvoiceStatus.Cancelled;
            invoice.Notes = (invoice.Notes ?? "") + $"\n[ANNULATION] {request.Reason}";

            // Restore stock
            foreach (var line in invoice.Lines.Where(l => l.StockItemId.HasValue))
            {
                var stockItem = await _context.StockItems.FindAsync(new object[] { line.StockItemId!.Value }, ct);
                if (stockItem != null)
                {
                    stockItem.CurrentStock += (int)line.Quantity;
                }
            }

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<bool>.Success(true);
        }
    }

    // ===== Record Payment Handler =====
    public class RecordPaymentHandler : IRequestHandler<RecordPaymentCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICounterService _counterService;
        private readonly ICurrentUserService _currentUser;

        public RecordPaymentHandler(
            IApplicationDbContext context,
            ICounterService counterService,
            ICurrentUserService currentUser)
        {
            _context = context;
            _counterService = counterService;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(RecordPaymentCommand request, CancellationToken ct)
        {
            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(x => x.Id == request.InvoiceId && !x.IsDeleted, ct);

            if (invoice == null)
                return Result<Guid>.Failure("Facture introuvable");

            if (invoice.Status == InvoiceStatus.Cancelled)
                return Result<Guid>.Failure("Facture annulée");

            var remainingBalance = invoice.BalanceDue;
            if (request.Amount > remainingBalance + 0.01m) // Tolerance for rounding
                return Result<Guid>.Failure($"Montant exceeds le restant dû ({remainingBalance:F2})");

            var paymentNumber = await _counterService.GetNextNumberAsync("PAY", ct);

            var payment = new Payment
            {
                PaymentNumber = paymentNumber,
                InvoiceId = invoice.Id,
                PatientId = invoice.PatientId,
                Amount = request.Amount,
                PaymentMethod = (PaymentMethod)Enum.Parse(typeof(PaymentMethod), request.PaymentMethod),
                Reference = request.Reference,
                Notes = request.Notes,
                TenantId = invoice.TenantId
            };

            _context.Payments.Add(payment);

            invoice.AmountPaid += request.Amount;
            invoice.Status = invoice.BalanceDue <= 0 ? InvoiceStatus.Paid : InvoiceStatus.PartiallyPaid;

            // Create cash movement
            var cashMovement = new CashMovement
            {
                MovementType = CashMovementType.Income,
                Category = "PaymentReceived",
                Amount = request.Amount,
                PaymentMethod = (PaymentMethod)Enum.Parse(typeof(PaymentMethod), request.PaymentMethod),
                Reference = paymentNumber,
                Description = $"Paiement facture {invoice.InvoiceNumber}",
                PaymentId = payment.Id,
                TenantId = invoice.TenantId
            };
            _context.CashMovements.Add(cashMovement);

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(payment.Id);
        }
    }

    // ===== Delete Handler =====
    public class DeleteInvoiceHandler : IRequestHandler<DeleteInvoiceCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;

        public DeleteInvoiceHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> Handle(DeleteInvoiceCommand request, CancellationToken ct)
        {
            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (invoice == null)
                return Result<bool>.Failure("Facture introuvable");

            if (invoice.Status != InvoiceStatus.Draft)
                return Result<bool>.Failure("Seules les factures en brouillon peuvent être supprimées");

            invoice.IsDeleted = true;

            await _context.SaveChangesAsync(ct);

            return Result<bool>.Success(true);
        }
    }
}
