using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.MasterData.Articles.DTOs;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.MasterData.Articles.Commands;

// ============================================================
// CREATE ARTICLE
// ============================================================
public record CreateArticleCommand(
    string? Code,
    string? Barcode,
    string Name,
    string? Description,
    Guid CategoryId,
    Guid UnitId,
    Guid? PackagingId,
    decimal PurchasePrice,
    decimal SellingPrice,
    Guid? VatRateId,
    int ReorderLevel,
    int MinStockLevel,
    int MaxStockLevel,
    bool RequiresPrescription,
    bool IsActive
) : IRequest<Result<Guid>>;

// Validateur
public class CreateArticleCommandValidator : AbstractValidator<CreateArticleCommand>
{
    public CreateArticleCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("La désignation est obligatoire")
            .MaximumLength(200).WithMessage("La désignation ne peut pas dépasser 200 caractères");

        RuleFor(x => x.Code)
            .MaximumLength(20).WithMessage("Le code ne peut pas dépasser 20 caractères")
            .Matches(@"^[A-Z0-9\-_]+$").WithMessage("Le code ne peut contenir que des majuscules, chiffres, tirets et underscores");

        RuleFor(x => x.Barcode)
            .MaximumLength(50).WithMessage("Le barcode ne peut pas dépasser 50 caractères");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("La famille est obligatoire");

        RuleFor(x => x.UnitId)
            .NotEmpty().WithMessage("L'unité de mesure est obligatoire");

        RuleFor(x => x.PurchasePrice)
            .GreaterThanOrEqualTo(0).WithMessage("Le prix d'achat doit être positif ou nul");

        RuleFor(x => x.SellingPrice)
            .GreaterThan(0).WithMessage("Le prix de vente doit être supérieur à 0")
            .GreaterThan(x => x.PurchasePrice).WithMessage("Le prix de vente doit être supérieur au prix d'achat");

        RuleFor(x => x.ReorderLevel)
            .GreaterThanOrEqualTo(0).WithMessage("Le niveau de réapprovisionnement doit être positif");

        RuleFor(x => x.MinStockLevel)
            .GreaterThanOrEqualTo(0).WithMessage("Le stock minimum doit être positif");

        RuleFor(x => x.MaxStockLevel)
            .GreaterThanOrEqualTo(x => x.MinStockLevel)
            .WithMessage("Le stock maximum doit être supérieur ou égal au stock minimum");
    }
}

// Handler
public class CreateArticleHandler : IRequestHandler<CreateArticleCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly ICounterService _counterService;

    public CreateArticleHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        ICounterService counterService)
    {
        _context = context;
        _currentUser = currentUser;
        _counterService = counterService;
    }

    public async Task<Result<Guid>> Handle(CreateArticleCommand request, CancellationToken ct)
    {
        // Code uniqueness
        if (!string.IsNullOrWhiteSpace(request.Code))
        {
            var codeExists = await _context.StockItems
                .AnyAsync(x => x.Code == request.Code && !x.IsDeleted, ct);
            if (codeExists)
                return Result<Guid>.Failure("Un article avec ce code existe déjà");
        }

        // Barcode uniqueness (if provided)
        if (!string.IsNullOrWhiteSpace(request.Barcode))
        {
            var barcodeExists = await _context.StockItems
                .AnyAsync(x => x.Barcode == request.Barcode && !x.IsDeleted, ct);
            if (barcodeExists)
                return Result<Guid>.Failure("Un article avec ce barcode existe déjà");
        }

        // Validate category exists
        var categoryExists = await _context.StockCategories
            .AnyAsync(x => x.Id == request.CategoryId && !x.IsDeleted, ct);
        if (!categoryExists)
            return Result<Guid>.Failure("La famille sélectionnée n'existe pas");

        // Validate unit exists
        var unitExists = await _context.MeasurementUnits
            .AnyAsync(x => x.Id == request.UnitId && !x.IsDeleted && x.IsActive, ct);
        if (!unitExists)
            return Result<Guid>.Failure("L'unité de mesure sélectionnée n'existe pas ou est inactive");

        // Validate packaging if provided
        if (request.PackagingId.HasValue)
        {
            var packagingExists = await _context.Packagings
                .AnyAsync(x => x.Id == request.PackagingId && !x.IsDeleted && x.IsActive, ct);
            if (!packagingExists)
                return Result<Guid>.Failure("Le conditionnement sélectionné n'existe pas ou est inactif");
        }

        // Generate code if empty
        var code = string.IsNullOrWhiteSpace(request.Code)
            ? await _counterService.GetNextNumberAsync("ART", ct)
            : request.Code;

        var article = new Domain.Entities.StockItem
        {
            Id = Guid.NewGuid(),
            Code = code,
            Barcode = request.Barcode,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            CategoryId = request.CategoryId,
            UnitId = request.UnitId,
            PackagingId = request.PackagingId,
            PurchasePrice = request.PurchasePrice,
            SellingPrice = request.SellingPrice,
            VatRateId = request.VatRateId,
            ReorderLevel = request.ReorderLevel,
            MinStockLevel = request.MinStockLevel,
            MaxStockLevel = request.MaxStockLevel,
            RequiresPrescription = request.RequiresPrescription,
            IsActive = request.IsActive,
            TenantId = _currentUser.TenantId ?? Guid.Empty
        };

        _context.StockItems.Add(article);
        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

        return Result<Guid>.Success(article.Id);
    }
}

// ============================================================
// UPDATE ARTICLE
// ============================================================
public record UpdateArticleCommand(
    Guid Id,
    string Code,
    string? Barcode,
    string Name,
    string? Description,
    Guid CategoryId,
    Guid UnitId,
    Guid? PackagingId,
    decimal PurchasePrice,
    decimal SellingPrice,
    Guid? VatRateId,
    int ReorderLevel,
    int MinStockLevel,
    int MaxStockLevel,
    bool RequiresPrescription,
    bool IsActive
) : IRequest<Result<Guid>>;

// Validateur
public class UpdateArticleCommandValidator : AbstractValidator<UpdateArticleCommand>
{
    public UpdateArticleCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID article obligatoire");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("La désignation est obligatoire")
            .MaximumLength(200).WithMessage("La désignation ne peut pas dépasser 200 caractères");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Le code est obligatoire")
            .MaximumLength(20).WithMessage("Le code ne peut pas dépasser 20 caractères")
            .Matches(@"^[A-Z0-9\-_]+$").WithMessage("Le code ne peut contenir que des majuscules, chiffres, tirets et underscores");

        RuleFor(x => x.Barcode)
            .MaximumLength(50).WithMessage("Le barcode ne peut pas dépasser 50 caractères");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("La famille est obligatoire");

        RuleFor(x => x.UnitId)
            .NotEmpty().WithMessage("L'unité de mesure est obligatoire");

        RuleFor(x => x.PurchasePrice)
            .GreaterThanOrEqualTo(0).WithMessage("Le prix d'achat doit être positif ou nul");

        RuleFor(x => x.SellingPrice)
            .GreaterThan(0).WithMessage("Le prix de vente doit être supérieur à 0");

        RuleFor(x => x.ReorderLevel)
            .GreaterThanOrEqualTo(0).WithMessage("Le niveau de réapprovisionnement doit être positif");

        RuleFor(x => x.MinStockLevel)
            .GreaterThanOrEqualTo(0).WithMessage("Le stock minimum doit être positif");

        RuleFor(x => x.MaxStockLevel)
            .GreaterThanOrEqualTo(x => x.MinStockLevel)
            .WithMessage("Le stock maximum doit être supérieur ou égal au stock minimum");
    }
}

// Handler
public class UpdateArticleHandler : IRequestHandler<UpdateArticleCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateArticleHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(UpdateArticleCommand request, CancellationToken ct)
    {
        var article = await _context.StockItems
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

        if (article == null)
            return Result<Guid>.Failure("Article introuvable");

        // Code uniqueness (excluding current)
        var codeExists = await _context.StockItems
            .AnyAsync(x => x.Code == request.Code && x.Id != request.Id && !x.IsDeleted, ct);
        if (codeExists)
            return Result<Guid>.Failure("Un article avec ce code existe déjà");

        // Barcode uniqueness (excluding current)
        if (!string.IsNullOrWhiteSpace(request.Barcode))
        {
            var barcodeExists = await _context.StockItems
                .AnyAsync(x => x.Barcode == request.Barcode && x.Id != request.Id && !x.IsDeleted, ct);
            if (barcodeExists)
                return Result<Guid>.Failure("Un article avec ce barcode existe déjà");
        }

        article.Code = request.Code.ToUpperInvariant().Trim();
        article.Barcode = request.Barcode?.Trim();
        article.Name = request.Name.Trim();
        article.Description = request.Description?.Trim();
        article.CategoryId = request.CategoryId;
        article.UnitId = request.UnitId;
        article.PackagingId = request.PackagingId;
        article.PurchasePrice = request.PurchasePrice;
        article.SellingPrice = request.SellingPrice;
        article.VatRateId = request.VatRateId;
        article.ReorderLevel = request.ReorderLevel;
        article.MinStockLevel = request.MinStockLevel;
        article.MaxStockLevel = request.MaxStockLevel;
        article.RequiresPrescription = request.RequiresPrescription;
        article.IsActive = request.IsActive;

        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

        return Result<Guid>.Success(article.Id);
    }
}

// ============================================================
// ARCHIVE / TOGGLE ACTIVE
// ============================================================
public record ArchiveArticleCommand(Guid Id) : IRequest<Result<Guid>>;

public class ArchiveArticleValidator : AbstractValidator<ArchiveArticleCommand>
{
    public ArchiveArticleValidator() => RuleFor(x => x.Id).NotEmpty();
}

public class ArchiveArticleHandler : IRequestHandler<ArchiveArticleCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ArchiveArticleHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(ArchiveArticleCommand request, CancellationToken ct)
    {
        var article = await _context.StockItems
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

        if (article == null)
            return Result<Guid>.Failure("Article introuvable");

        article.IsActive = !article.IsActive;

        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

        var status = article.IsActive ? "activé" : "archivé";
        return Result<Guid>.Success(article.Id);
    }
}

// ============================================================
// DELETE ARTICLE (soft delete)
// ============================================================
public record DeleteArticleCommand(Guid Id) : IRequest<Result<bool>>;

public class DeleteArticleValidator : AbstractValidator<DeleteArticleCommand>
{
    public DeleteArticleValidator() => RuleFor(x => x.Id).NotEmpty();
}

public class DeleteArticleHandler : IRequestHandler<DeleteArticleCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DeleteArticleHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<bool>> Handle(DeleteArticleCommand request, CancellationToken ct)
    {
        var article = await _context.StockItems
            .Include(x => x.Batches)
            .Include(x => x.InvoiceLines)
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

        if (article == null)
            return Result<bool>.Failure("Article introuvable");

        // Cannot delete if has batches with stock
        var activeBatches = article.Batches.Count(b => !b.IsDeleted && b.Quantity > 0);
        if (activeBatches > 0)
            return Result<bool>.Failure(
                $"Suppression impossible : l'article a {activeBatches} lot(s) avec du stock. "
              + "Videz d'abord les lots ou effectuez un retour fournisseur.");

        // Cannot delete if has been used in invoices
        if (article.InvoiceLines.Any(l => l.StockItemId == article.Id && !l.Invoice.IsDeleted))
            return Result<bool>.Failure(
                "Suppression impossible : l'article apparaît dans des factures ou commandes. "
              + "Archiver l'article à la place.");

        // Soft delete
        article.IsDeleted = true;
        article.IsActive = false;
        article.DeletedBy = _currentUser.UserId.ToString();
        article.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

        return Result<bool>.Success(true);
    }
}
