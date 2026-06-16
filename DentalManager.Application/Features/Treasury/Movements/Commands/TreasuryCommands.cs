using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.Treasury.Movements.DTOs;
using DentalManager.Domain.Entities;
using DentalManager.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.Treasury.Movements.Commands;

public static class TreasuryCommands
{
    // ===== Validators =====
    public class CreateCashMovementValidator : AbstractValidator<CreateCashMovementCommand>
    {
        public CreateCashMovementValidator()
        {
            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("La date est obligatoire");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Type invalide");

            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("La catégorie est obligatoire");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Le montant doit être positif");

            RuleFor(x => x.PaymentMethod)
                .IsInEnum().WithMessage("Méthode de paiement invalide");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("La description est obligatoire")
                .MaximumLength(500);
        }
    }

    public class ReconcileCashMovementValidator : AbstractValidator<ReconcileCashMovementCommand>
    {
        public ReconcileCashMovementValidator()
        {
            RuleFor(x => x.CashMovementId)
                .NotEmpty().WithMessage("Le mouvement est obligatoire");

            RuleFor(x => x.BankStatementLineId)
                .NotEmpty().WithMessage("La ligne bancaire est obligatoire");
        }
    }

    // ===== Create Handler =====
    public class CreateCashMovementHandler : IRequestHandler<CreateCashMovementCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICounterService _counterService;
        private readonly ICurrentUserService _currentUser;

        public CreateCashMovementHandler(
            IApplicationDbContext context,
            ICounterService counterService,
            ICurrentUserService currentUser)
        {
            _context = context;
            _counterService = counterService;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(CreateCashMovementCommand request, CancellationToken ct)
        {
            var movementType = Enum.Parse<CashMovementType>(request.Type);
            var paymentMethod = Enum.Parse<PaymentMethod>(request.PaymentMethod);

            var movementNumber = await _counterService.GetNextNumberAsync(
                movementType == CashMovementType.Income ? "CIN" : "CEX", ct);

            var movement = new CashMovement
            {
                MovementNumber = movementNumber,
                Date = request.Date,
                MovementType = movementType,
                Category = request.Category,
                Amount = request.Amount,
                PaymentMethod = paymentMethod,
                Reference = request.Reference,
                Description = request.Description,
                IsReconciled = false,
                TenantId = _currentUser.TenantId ?? Guid.Empty
            };

            _context.CashMovements.Add(movement);
            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(movement.Id);
        }
    }

    // ===== Update Handler =====
    public class UpdateCashMovementHandler : IRequestHandler<UpdateCashMovementCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public UpdateCashMovementHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(UpdateCashMovementCommand request, CancellationToken ct)
        {
            var movement = await _context.CashMovements
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (movement == null)
                return Result<Guid>.Failure("Mouvement introuvable");

            if (movement.IsReconciled)
                return Result<Guid>.Failure("Impossible de modifier un mouvement rapproché");

            movement.Date = request.Date;
            movement.MovementType = Enum.Parse<CashMovementType>(request.Type);
            movement.Category = request.Category;
            movement.Amount = request.Amount;
            movement.PaymentMethod = Enum.Parse<PaymentMethod>(request.PaymentMethod);
            movement.Reference = request.Reference;
            movement.Description = request.Description;

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(movement.Id);
        }
    }

    // ===== Delete Handler =====
    public class DeleteCashMovementHandler : IRequestHandler<DeleteCashMovementCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public DeleteCashMovementHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<bool>> Handle(DeleteCashMovementCommand request, CancellationToken ct)
        {
            var movement = await _context.CashMovements
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (movement == null)
                return Result<bool>.Failure("Mouvement introuvable");

            if (movement.IsReconciled)
                return Result<bool>.Failure("Impossible de supprimer un mouvement rapproché");

            movement.IsDeleted = true;

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<bool>.Success(true);
        }
    }

    // ===== Reconcile Handler =====
    public class ReconcileCashMovementHandler : IRequestHandler<ReconcileCashMovementCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public ReconcileCashMovementHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(ReconcileCashMovementCommand request, CancellationToken ct)
        {
            var movement = await _context.CashMovements
                .FirstOrDefaultAsync(x => x.Id == request.CashMovementId && !x.IsDeleted, ct);

            if (movement == null)
                return Result<Guid>.Failure("Mouvement introuvable");

            if (movement.IsReconciled)
                return Result<Guid>.Failure("Mouvement déjà rapproché");

            movement.IsReconciled = true;
            movement.ReconciledAt = DateTime.Now;

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(movement.Id);
        }
    }

    // ===== Unreconcile Handler =====
    public class UnreconcileCashMovementHandler : IRequestHandler<UnreconcileCashMovementCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public UnreconcileCashMovementHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<bool>> Handle(UnreconcileCashMovementCommand request, CancellationToken ct)
        {
            var movement = await _context.CashMovements
                .FirstOrDefaultAsync(x => x.Id == request.CashMovementId && !x.IsDeleted, ct);

            if (movement == null)
                return Result<bool>.Failure("Mouvement introuvable");

            movement.IsReconciled = false;
            movement.ReconciledAt = null;

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<bool>.Success(true);
        }
    }
}
