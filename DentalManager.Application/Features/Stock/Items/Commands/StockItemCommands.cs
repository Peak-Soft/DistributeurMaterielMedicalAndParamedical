using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.Stock.Items.DTOs;
using DentalManager.Domain.Entities;
using DentalManager.Domain.Enums;
using FluentValidation;
using MapsterMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.Stock.Items.Commands;

public static class StockItemCommands
{
    // ===== Validators =====
    public class CreateStockItemValidator : AbstractValidator<CreateStockItemCommand>
    {
        public CreateStockItemValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Le code est obligatoire")
                .MaximumLength(50).WithMessage("Le code ne peut pas dépasser 50 caractères");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Le nom est obligatoire")
                .MaximumLength(200).WithMessage("Le nom ne peut pas dépasser 200 caractères");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("La catégorie est obligatoire");

            RuleFor(x => x.UnitOfMeasure)
                .NotEmpty().WithMessage("L'unité de mesure est obligatoire");

            RuleFor(x => x.PurchasePrice)
                .GreaterThanOrEqualTo(0).WithMessage("Le prix d'achat doit être positif");

            RuleFor(x => x.SellingPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Le prix de vente doit être positif");

            RuleFor(x => x.VatRate)
                .InclusiveBetween(0, 1).WithMessage("Le taux de TVA doit être entre 0 et 1");

            RuleFor(x => x.ReorderLevel)
                .GreaterThanOrEqualTo(0).WithMessage("Le niveau de réapprovisionnement doit être positif");

            RuleFor(x => x.MinStockLevel)
                .GreaterThanOrEqualTo(0).WithMessage("Le stock minimum doit être positif");

            RuleFor(x => x.MaxStockLevel)
                .GreaterThanOrEqualTo(x => x.MinStockLevel)
                .WithMessage("Le stock maximum doit être supérieur ou égal au stock minimum");
        }
    }

    public class UpdateStockItemValidator : AbstractValidator<UpdateStockItemCommand>
    {
        public UpdateStockItemValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("L'ID est obligatoire");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Le code est obligatoire")
                .MaximumLength(50).WithMessage("Le code ne peut pas dépasser 50 caractères");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Le nom est obligatoire")
                .MaximumLength(200).WithMessage("Le nom ne peut pas dépasser 200 caractères");

            RuleFor(x => x.PurchasePrice)
                .GreaterThanOrEqualTo(0).WithMessage("Le prix d'achat doit être positif");

            RuleFor(x => x.SellingPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Le prix de vente doit être positif");
        }
    }

    public class AdjustStockValidator : AbstractValidator<AdjustStockCommand>
    {
        public AdjustStockValidator()
        {
            RuleFor(x => x.StockItemId)
                .NotEmpty().WithMessage("L'article est obligatoire");

            RuleFor(x => x.Quantity)
                .NotEqual(0).WithMessage("La quantité ne peut pas être zéro");

            RuleFor(x => x.MovementType)
                .IsInEnum().WithMessage("Type de mouvement invalide");

            RuleFor(x => x)
                .Must(x => x.Quantity > 0 || x.MovementType == StockMovementTypeCommand.Adjustment 
                        || x.MovementType == StockMovementTypeCommand.Damaged
                        || x.MovementType == StockMovementTypeCommand.Return)
                .WithMessage("La quantité doit être positive pour ce type de mouvement");
        }
    }

    // ===== Create Handler =====
    public class CreateStockItemHandler : IRequestHandler<CreateStockItemCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ICounterService _counterService;
        private readonly ICurrentUserService _currentUser;

        public CreateStockItemHandler(
            IApplicationDbContext context,
            IMapper mapper,
            ICounterService counterService,
            ICurrentUserService currentUser)
        {
            _context = context;
            _mapper = mapper;
            _counterService = counterService;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(CreateStockItemCommand request, CancellationToken ct)
        {
            // Check if code already exists
            var exists = await _context.StockItems
                .AnyAsync(x => x.Code == request.Code && !x.IsDeleted, ct);

            if (exists)
                return Result<Guid>.Failure("Un article avec ce code existe déjà");

            // Generate code if empty
            var code = string.IsNullOrEmpty(request.Code) 
                ? await _counterService.GetNextNumberAsync("STOCK", ct)
                : request.Code;

            var stockItem = new StockItem
            {
                Code = code,
                Barcode = request.Barcode,
                Name = request.Name,
                Description = request.Description,
                CategoryId = request.CategoryId,
                UnitOfMeasure = request.UnitOfMeasure,
                PurchasePrice = request.PurchasePrice,
                SellingPrice = request.SellingPrice,
                VatRate = request.VatRate,
                ReorderLevel = request.ReorderLevel,
                MinStockLevel = request.MinStockLevel,
                MaxStockLevel = request.MaxStockLevel,
                RequiresPrescription = request.RequiresPrescription,
                IsActive = true,
                TenantId = _currentUser.TenantId ?? Guid.Empty
            };

            _context.StockItems.Add(stockItem);
            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            // Add initial batches with stock
            if (request.InitialBatches != null && request.InitialBatches.Any())
            {
                int totalQuantity = 0;
                foreach (var batchCmd in request.InitialBatches)
                {
                    var batch = new StockBatch
                    {
                        StockItemId = stockItem.Id,
                        LotNumber = batchCmd.LotNumber,
                        ManufacturingDate = batchCmd.ManufacturingDate,
                        ExpirationDate = batchCmd.ExpirationDate,
                        Quantity = batchCmd.Quantity,
                        TenantId = stockItem.TenantId
                    };
                    _context.StockBatches.Add(batch);
                    totalQuantity += batchCmd.Quantity;
                }

                stockItem.CurrentStock = totalQuantity;
                await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);
            }

            return Result<Guid>.Success(stockItem.Id);
        }
    }

    // ===== Update Handler =====
    public class UpdateStockItemHandler : IRequestHandler<UpdateStockItemCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public UpdateStockItemHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Result<Guid>> Handle(UpdateStockItemCommand request, CancellationToken ct)
        {
            var stockItem = await _context.StockItems
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (stockItem == null)
                return Result<Guid>.Failure("Article introuvable");

            // Check if code is unique (excluding current item)
            var codeExists = await _context.StockItems
                .AnyAsync(x => x.Code == request.Code && x.Id != request.Id && !x.IsDeleted, ct);

            if (codeExists)
                return Result<Guid>.Failure("Un article avec ce code existe déjà");

            stockItem.Code = request.Code;
            stockItem.Barcode = request.Barcode;
            stockItem.Name = request.Name;
            stockItem.Description = request.Description;
            stockItem.CategoryId = request.CategoryId;
            stockItem.UnitOfMeasure = request.UnitOfMeasure;
            stockItem.PurchasePrice = request.PurchasePrice;
            stockItem.SellingPrice = request.SellingPrice;
            stockItem.VatRate = request.VatRate;
            stockItem.ReorderLevel = request.ReorderLevel;
            stockItem.MinStockLevel = request.MinStockLevel;
            stockItem.MaxStockLevel = request.MaxStockLevel;
            stockItem.RequiresPrescription = request.RequiresPrescription;
            stockItem.IsActive = request.IsActive;

            await _context.SaveChangesAsync(ct);

            return Result<Guid>.Success(stockItem.Id);
        }
    }

    // ===== Delete Handler =====
    public class DeleteStockItemHandler : IRequestHandler<DeleteStockItemCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;

        public DeleteStockItemHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> Handle(DeleteStockItemCommand request, CancellationToken ct)
        {
            var stockItem = await _context.StockItems
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (stockItem == null)
                return Result<bool>.Failure("Article introuvable");

            // Check if there are movements
            var hasMovements = await _context.StockMovements
                .AnyAsync(x => x.StockItemId == request.Id, ct);

            if (hasMovements)
            {
                // Soft delete
                stockItem.IsDeleted = true;
                stockItem.IsActive = false;
            }
            else
            {
                // Hard delete if no movements
                _context.StockItems.Remove(stockItem);
            }

            await _context.SaveChangesAsync(ct);

            return Result<bool>.Success(true);
        }
    }

    // ===== Adjust Stock Handler =====
    public class AdjustStockHandler : IRequestHandler<AdjustStockCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public AdjustStockHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<bool>> Handle(AdjustStockCommand request, CancellationToken ct)
        {
            var stockItem = await _context.StockItems
                .FirstOrDefaultAsync(x => x.Id == request.StockItemId && !x.IsDeleted, ct);

            if (stockItem == null)
                return Result<bool>.Failure("Article introuvable");

            // For sales, check availability
            if (request.MovementType == StockMovementTypeCommand.Sale)
            {
                if (stockItem.CurrentStock < request.Quantity)
                    return Result<bool>.Failure($"Stock insuffisant. Disponible: {stockItem.CurrentStock}");
            }

            // Determine sign based on movement type
            int sign = IsEntryMovement(request.MovementType) ? 1 : -1;
            int adjustedQuantity = request.Quantity * sign;

            // Update stock
            stockItem.CurrentStock += adjustedQuantity;

            if (stockItem.CurrentStock < 0)
                return Result<bool>.Failure("Le stock ne peut pas être négatif");

            // Add movement record
            var movement = new StockMovement
            {
                StockItemId = stockItem.Id,
                MovementType = (StockMovementType)request.MovementType,
                Quantity = request.Quantity * sign,
                Reference = request.Reference,
                Notes = request.Notes,
                UnitPrice = stockItem.PurchasePrice,
                TenantId = stockItem.TenantId
            };

            _context.StockMovements.Add(movement);

            // Add batch if entry and lot provided
            if (sign > 0 && !string.IsNullOrEmpty(request.LotNumber))
            {
                var batch = new StockBatch
                {
                    StockItemId = stockItem.Id,
                    LotNumber = request.LotNumber,
                    ExpirationDate = request.ExpirationDate ?? DateTime.Now.AddYears(1),
                    Quantity = request.Quantity,
                    TenantId = stockItem.TenantId
                };
                _context.StockBatches.Add(batch);
            }

            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<bool>.Success(true);
        }

        private static bool IsEntryMovement(StockMovementTypeCommand type) => type switch
        {
            StockMovementTypeCommand.PurchaseReceipt => true,
            StockMovementTypeCommand.Return => true,
            StockMovementTypeCommand.Transfer => true,
            _ => false
        };
    }
}
