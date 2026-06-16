using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.Purchases.Orders.DTOs;
using DentalManager.Domain.Entities;
using DentalManager.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PurchaseOrderStatus = DentalManager.Domain.Enums.PurchaseOrderStatus;
using ReceiptStatus = DentalManager.Domain.Enums.ReceiptStatus;

namespace DentalManager.Application.Features.Purchases.Orders.Commands;

public static class PurchaseOrderCommands
{
    // ===== Validators =====
    public class CreatePurchaseOrderValidator : AbstractValidator<CreatePurchaseOrderCommand>
    {
        public CreatePurchaseOrderValidator()
        {
            RuleFor(x => x.SupplierId)
                .NotEmpty().WithMessage("Le fournisseur est obligatoire");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("La date est obligatoire")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("La date ne peut pas être dans le futur");

            RuleFor(x => x.ExpectedDeliveryDate)
                .NotEmpty().WithMessage("La date de livraison prévue est obligatoire")
                .GreaterThanOrEqualTo(x => x.Date).WithMessage("La date de livraison doit être après la date de commande");

            RuleFor(x => x.Lines)
                .NotEmpty().WithMessage("Au moins une ligne est requise");

            RuleForEach(x => x.Lines).ChildRules(line =>
            {
                line.RuleFor(l => l.StockItemId)
                    .NotEmpty().WithMessage("L'article est obligatoire");
                line.RuleFor(l => l.Quantity)
                    .GreaterThan(0).WithMessage("La quantité doit être positive");
                line.RuleFor(l => l.UnitPrice)
                    .GreaterThanOrEqualTo(0).WithMessage("Le prix unitaire doit être positif");
            });
        }
    }

    public class UpdatePurchaseOrderValidator : AbstractValidator<UpdatePurchaseOrderCommand>
    {
        public UpdatePurchaseOrderValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("L'ID est obligatoire");

            RuleFor(x => x.SupplierId)
                .NotEmpty().WithMessage("Le fournisseur est obligatoire");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Statut invalide");

            RuleFor(x => x.Lines)
                .NotEmpty().WithMessage("Au moins une ligne est requise");
        }
    }

    public class CancelPurchaseOrderValidator : AbstractValidator<CancelPurchaseOrderCommand>
    {
        public CancelPurchaseOrderValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("L'ID est obligatoire");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Le motif d'annulation est obligatoire")
                .MaximumLength(500).WithMessage("Le motif ne peut pas dépasser 500 caractères");
        }
    }

    // ===== Create Handler =====
    public class CreatePurchaseOrderHandler : IRequestHandler<CreatePurchaseOrderCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICounterService _counterService;
        private readonly ICurrentUserService _currentUser;

        public CreatePurchaseOrderHandler(
            IApplicationDbContext context,
            ICounterService counterService,
            ICurrentUserService currentUser)
        {
            _context = context;
            _counterService = counterService;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(CreatePurchaseOrderCommand request, CancellationToken ct)
        {
            var supplier = await _context.Suppliers.FindAsync(new object[] { request.SupplierId }, ct);
            if (supplier == null || supplier.IsDeleted)
                return Result<Guid>.Failure("Fournisseur introuvable");

            var orderNumber = await _counterService.GetNextNumberAsync("PO", ct);

            var order = new PurchaseOrder
            {
                OrderNumber = orderNumber,
                SupplierId = request.SupplierId,
                Date = request.Date,
                ExpectedDeliveryDate = request.ExpectedDeliveryDate,
                Status = PurchaseOrderStatus.Draft,
                Notes = request.Notes,
                TenantId = _currentUser.TenantId ?? Guid.Empty
            };

            _context.PurchaseOrders.Add(order);

            foreach (var line in request.Lines)
            {
                var stockItem = await _context.StockItems.FindAsync(new object[] { line.StockItemId }, ct);
                if (stockItem == null) continue;

                var orderLine = new PurchaseOrderLine
                {
                    PurchaseOrderId = order.Id,
                    StockItemId = line.StockItemId,
                    Quantity = line.Quantity,
                    OrderedQuantity = line.Quantity,
                    ReceivedQuantity = 0,
                    UnitPrice = line.UnitPrice,
                    VatRate = stockItem.VatRate?.Rate ?? 0m,
                    TenantId = order.TenantId
                };
                _context.PurchaseOrderLines.Add(orderLine);
            }

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(order.Id);
        }
    }

    // ===== Update Handler =====
    public class UpdatePurchaseOrderHandler : IRequestHandler<UpdatePurchaseOrderCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public UpdatePurchaseOrderHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(UpdatePurchaseOrderCommand request, CancellationToken ct)
        {
            var order = await _context.PurchaseOrders
                .Include(x => x.Lines)
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (order == null)
                return Result<Guid>.Failure("Commande introuvable");

            if (order.Status != PurchaseOrderStatus.Draft && order.Status != PurchaseOrderStatus.Sent)
                return Result<Guid>.Failure("Impossible de modifier une commande déjà reçue ou annulée");

            order.SupplierId = request.SupplierId;
            order.Date = request.Date;
            order.ExpectedDeliveryDate = request.ExpectedDeliveryDate;
            order.Status = (PurchaseOrderStatus)Enum.Parse(typeof(PurchaseOrderStatus), request.Status);
            order.Notes = request.Notes;

            // Remove existing lines
            _context.PurchaseOrderLines.RemoveRange(order.Lines);

            // Add new lines
            foreach (var line in request.Lines)
            {
                var orderLine = new PurchaseOrderLine
                {
                    PurchaseOrderId = order.Id,
                    StockItemId = line.StockItemId,
                    Quantity = line.Quantity,
                    OrderedQuantity = line.Quantity,
                    ReceivedQuantity = 0,
                    UnitPrice = line.UnitPrice,
                    TenantId = order.TenantId
                };
                _context.PurchaseOrderLines.Add(orderLine);
            }

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(order.Id);
        }
    }

    // ===== Validate Handler =====
    public class ValidatePurchaseOrderHandler : IRequestHandler<ValidatePurchaseOrderCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public ValidatePurchaseOrderHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(ValidatePurchaseOrderCommand request, CancellationToken ct)
        {
            var order = await _context.PurchaseOrders
                .Include(x => x.Lines)
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (order == null)
                return Result<Guid>.Failure("Commande introuvable");

            if (order.Status != PurchaseOrderStatus.Draft)
                return Result<Guid>.Failure("Seules les commandes en brouillon peuvent être validées");

            order.Status = PurchaseOrderStatus.Sent;

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(order.Id);
        }
    }

    // ===== Cancel Handler =====
    public class CancelPurchaseOrderHandler : IRequestHandler<CancelPurchaseOrderCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public CancelPurchaseOrderHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(CancelPurchaseOrderCommand request, CancellationToken ct)
        {
            var order = await _context.PurchaseOrders
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (order == null)
                return Result<Guid>.Failure("Commande introuvable");

            if (order.Status == PurchaseOrderStatus.Received || order.Status == PurchaseOrderStatus.Cancelled)
                return Result<Guid>.Failure("Impossible d'annuler cette commande");

            order.Status = PurchaseOrderStatus.Cancelled;
            order.Notes = (order.Notes ?? "") + $"\n[ANNULATION] {request.Reason}";

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(order.Id);
        }
    }

    // ===== Delete Handler =====
    public class DeletePurchaseOrderHandler : IRequestHandler<DeletePurchaseOrderCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;

        public DeletePurchaseOrderHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> Handle(DeletePurchaseOrderCommand request, CancellationToken ct)
        {
            var order = await _context.PurchaseOrders
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (order == null)
                return Result<bool>.Failure("Commande introuvable");

            if (order.Status != PurchaseOrderStatus.Draft)
                return Result<bool>.Failure("Seules les commandes en brouillon peuvent être supprimées");

            order.IsDeleted = true;

            await _context.SaveChangesAsync(ct);

            return Result<bool>.Success(true);
        }
    }

    // ===== Receive Handler =====
    public class ReceivePurchaseOrderHandler : IRequestHandler<ReceivePurchaseOrderCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICounterService _counterService;
        private readonly ICurrentUserService _currentUser;

        public ReceivePurchaseOrderHandler(
            IApplicationDbContext context,
            ICounterService counterService,
            ICurrentUserService currentUser)
        {
            _context = context;
            _counterService = counterService;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(ReceivePurchaseOrderCommand request, CancellationToken ct)
        {
            var order = await _context.PurchaseOrders
                .Include(x => x.Lines)
                .FirstOrDefaultAsync(x => x.Id == request.OrderId && !x.IsDeleted, ct);

            if (order == null)
                return Result<Guid>.Failure("Commande introuvable");

            if (order.Status == PurchaseOrderStatus.Cancelled)
                return Result<Guid>.Failure("Commande annulée");

            var receiptNumber = await _counterService.GetNextNumberAsync("PR", ct);

            var receipt = new PurchaseReceipt
            {
                ReceiptNumber = receiptNumber,
                PurchaseOrderId = order.Id,
                Date = DateTime.Now,
                Status = ReceiptStatus.Completed,
                TenantId = order.TenantId
            };

            _context.PurchaseReceipts.Add(receipt);

            foreach (var line in request.Lines)
            {
                var stockItem = await _context.StockItems
                    .FirstOrDefaultAsync(x => x.Id == line.StockItemId && !x.IsDeleted, ct);

                if (stockItem == null) continue;

                // Create receipt line
                var receiptLine = new PurchaseReceiptLine
                {
                    PurchaseReceiptId = receipt.Id,
                    StockItemId = line.StockItemId,
                    LotNumber = line.LotNumber,
                    ExpirationDate = line.ExpirationDate,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    TenantId = order.TenantId
                };
                _context.PurchaseReceiptLines.Add(receiptLine);

                // Update stock
                stockItem.CurrentStock += (int)line.Quantity;

                // Add stock batch
                var batch = new StockBatch
                {
                    StockItemId = line.StockItemId,
                    LotNumber = line.LotNumber,
                    ExpirationDate = line.ExpirationDate,
                    Quantity = (int)line.Quantity,
                    TenantId = order.TenantId
                };
                _context.StockBatches.Add(batch);

                // Add stock movement
                var movement = new StockMovement
                {
                    StockItemId = line.StockItemId,
                    MovementType = StockMovementType.PurchaseReceipt,
                    Quantity = (int)line.Quantity,
                    LotNumber = line.LotNumber,
                    Reference = order.OrderNumber,
                    UnitPrice = line.UnitPrice,
                    TenantId = order.TenantId
                };
                _context.StockMovements.Add(movement);

                // Update order line received quantity
                var orderLine = order.Lines.FirstOrDefault(l => l.StockItemId == line.StockItemId);
                if (orderLine != null)
                {
                    orderLine.ReceivedQuantity += line.Quantity;
                }
            }

            // Check if order is fully received
            var allFullyReceived = order.Lines.All(l => l.ReceivedQuantity >= l.OrderedQuantity);
            order.Status = allFullyReceived ? PurchaseOrderStatus.Received : PurchaseOrderStatus.PartiallyReceived;

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(receipt.Id);
        }
    }
}
