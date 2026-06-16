using MediatR;
using DentalManager.Application.Common.Models;

namespace DentalManager.Application.Features.MasterData.Categories.DTOs;

// ===== Stock Category DTOs =====
public record StockCategoryDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    string? Color,
    int ItemCount,
    bool IsActive
);

public record CreateStockCategoryCommand(
    string Code,
    string Name,
    string? Description,
    string? Color
) : IRequest<Result<Guid>>;

public record UpdateStockCategoryCommand(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    string? Color,
    bool IsActive
) : IRequest<Result<Guid>>;

// ===== Act Category DTOs =====
public record ActCategoryDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    string? Color,
    int ActCount,
    bool IsActive
);

public record CreateActCategoryCommand(
    string Code,
    string Name,
    string? Description,
    string? Color
) : IRequest<Result<Guid>>;

public record UpdateActCategoryCommand(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    string? Color,
    bool IsActive
) : IRequest<Result<Guid>>;

// ===== Expense Category DTOs =====
public record ExpenseCategoryDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive
);

public record CreateExpenseCategoryCommand(
    string Code,
    string Name,
    string? Description
) : IRequest<Result<Guid>>;

public record UpdateExpenseCategoryCommand(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive
) : IRequest<Result<Guid>>;

// ===== Act DTOs =====
public record ActDto(
    Guid Id,
    string Code,
    string Name,
    string CategoryName,
    decimal DefaultPrice,
    decimal VatRate,
    string? Description,
    bool IsActive
);

public record CreateActCommand(
    string Code,
    string Name,
    Guid CategoryId,
    decimal DefaultPrice,
    decimal VatRate,
    string? Description
) : IRequest<Result<Guid>>;

public record UpdateActCommand(
    Guid Id,
    string Code,
    string Name,
    Guid CategoryId,
    decimal DefaultPrice,
    decimal VatRate,
    string? Description,
    bool IsActive
) : IRequest<Result<Guid>>;

// ===== Supplier DTOs =====
public record SupplierDto(
    Guid Id,
    string Code,
    string Name,
    string? ContactPerson,
    string? Phone,
    string? Email,
    string? Address,
    string? TaxId,
    int PaymentTerms,
    bool IsActive
);

public record CreateSupplierCommand(
    string Code,
    string Name,
    string? ContactPerson,
    string? Phone,
    string? Email,
    string? Address,
    string? TaxId,
    int PaymentTerms
) : IRequest<Result<Guid>>;

public record UpdateSupplierCommand(
    Guid Id,
    string Code,
    string Name,
    string? ContactPerson,
    string? Phone,
    string? Email,
    string? Address,
    string? TaxId,
    int PaymentTerms,
    bool IsActive
) : IRequest<Result<Guid>>;

// ===== Queries =====
public record GetStockCategoriesQuery(bool? IsActive) : IRequest<IReadOnlyList<StockCategoryDto>>;
public record GetActCategoriesQuery(bool? IsActive) : IRequest<IReadOnlyList<ActCategoryDto>>;
public record GetExpenseCategoriesQuery(bool? IsActive) : IRequest<IReadOnlyList<ExpenseCategoryDto>>;
public record GetActsWithPaginationQuery(Guid? CategoryId, bool? IsActive, int Page, int PageSize) : IRequest<PagedResult<ActDto>>;
public record GetSuppliersWithPaginationQuery(string? SearchTerm, bool? IsActive, int Page, int PageSize) : IRequest<PagedResult<SupplierDto>>;
