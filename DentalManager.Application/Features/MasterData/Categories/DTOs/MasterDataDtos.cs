using MediatR;
using DentalManager.Application.Common.Models;

namespace DentalManager.Application.Features.MasterData.Categories.DTOs;

#pragma warning disable CS8618

// ============================================================
// STOCK CATEGORY (existing)
// ============================================================
public record StockCategoryDto(Guid Id, string Code, string Name, string? Description, string? Color, int ItemCount, bool IsActive);
public record GetStockCategoriesQuery(bool? IsActive) : IRequest<IReadOnlyList<StockCategoryDto>>;

// ============================================================
// ACT CATEGORY (existing)
// ============================================================
public record ActCategoryDto(Guid Id, string Code, string Name, string? Description, string? Color, int ActCount, bool IsActive);
public record GetActCategoriesQuery(bool? IsActive) : IRequest<IReadOnlyList<ActCategoryDto>>;

// ============================================================
// EXPENSE CATEGORY (existing)
// ============================================================
public record ExpenseCategoryDto(Guid Id, string Code, string Name, string? Description, bool IsActive);
public record GetExpenseCategoriesQuery(bool? IsActive) : IRequest<IReadOnlyList<ExpenseCategoryDto>>;

// ============================================================
// ACT (existing)
// ============================================================
public record ActDto(Guid Id, string Code, string Name, string CategoryName, decimal DefaultPrice, decimal VatRate, string? Description, bool IsActive);
public record GetActsWithPaginationQuery(Guid? CategoryId, bool? IsActive, int Page, int PageSize) : IRequest<PagedResult<ActDto>>;

// ============================================================
// SUPPLIER (existing)
// ============================================================
public record SupplierDto(Guid Id, string Code, string Name, string? ContactPerson, string? Phone, string? Email, string? Address, string? TaxId, int PaymentTerms, bool IsActive);
public record GetSuppliersWithPaginationQuery(string? SearchTerm, bool? IsActive, int Page, int PageSize) : IRequest<PagedResult<SupplierDto>>;

// ============================================================
// MEASUREMENT UNIT
// ============================================================
public record MeasurementUnitDto(
    Guid Id, string Code, string Name, string? Symbol, string? Description,
    bool IsDecimal, int DecimalPlaces, bool IsActive
);

public record GetMeasurementUnitsQuery(bool? IsActive) : IRequest<IReadOnlyList<MeasurementUnitDto>>;

public record CreateMeasurementUnitCommand(
    string Code, string Name, string? Symbol, string? Description,
    bool IsDecimal, int DecimalPlaces
) : IRequest<Result<Guid>>;

public record UpdateMeasurementUnitCommand(
    Guid Id, string Code, string Name, string? Symbol, string? Description,
    bool IsDecimal, int DecimalPlaces, bool IsActive
) : IRequest<Result<Guid>>;

public record DeleteMeasurementUnitCommand(Guid Id) : IRequest<Result<bool>>;

// ============================================================
// PACKAGING
// ============================================================
public record PackagingDto(
    Guid Id, string Code, string Name, string? Description,
    int UnitsPerPackage, decimal PackageWeight, bool IsActive
);

public record GetPackagingsQuery(bool? IsActive) : IRequest<IReadOnlyList<PackagingDto>>;

public record CreatePackagingCommand(
    string Code, string Name, string? Description,
    int UnitsPerPackage, decimal PackageWeight
) : IRequest<Result<Guid>>;

public record UpdatePackagingCommand(
    Guid Id, string Code, string Name, string? Description,
    int UnitsPerPackage, decimal PackageWeight, bool IsActive
) : IRequest<Result<Guid>>;

public record DeletePackagingCommand(Guid Id) : IRequest<Result<bool>>;

// ============================================================
// VAT RATE
// ============================================================
public record VatRateDto(
    Guid Id, string Code, string Name, decimal Rate, string? Description,
    bool IsDefault, bool IsActive
);

public record GetVatRatesQuery(bool? IsActive) : IRequest<IReadOnlyList<VatRateDto>>;

public record CreateVatRateCommand(
    string Code, string Name, decimal Rate, string? Description, bool IsDefault
) : IRequest<Result<Guid>>;

public record UpdateVatRateCommand(
    Guid Id, string Code, string Name, decimal Rate, string? Description,
    bool IsDefault, bool IsActive
) : IRequest<Result<Guid>>;

// ============================================================
// CLIENT
// ============================================================
public record ClientDto(
    Guid Id, string Code, string Type, string FirstName, string LastName,
    string? CompanyName, string? Ice, string? Phone, string? Email,
    string? City, string? Country, bool IsActive,
    decimal TotalPurchases, decimal OutstandingBalance,
    DateTime? LastPurchaseDate, string? VatRateName
);

public record ClientDetailDto(
    Guid Id, string Code, string Type, string FirstName, string LastName,
    string? CompanyName, string? Ice, string? Rc, string? If, string? Cin,
    DateTime? BirthDate, string? Gender, string Phone, string? Phone2,
    string? Email, string? Address, string? City, string? Country, string? Notes,
    Guid? VatRateId, string? VatRateName, decimal VatRateValue,
    int PaymentDays, decimal CreditLimit,
    string? InsuranceName, string? InsurancePolicyNumber, decimal InsuranceRefundRate,
    bool IsActive, decimal TotalPurchases, decimal OutstandingBalance,
    DateTime? LastPurchaseDate, DateTime CreatedAt, string? CreatedBy
);

public record CreateClientCommand(
    string Type, string FirstName, string LastName, string? CompanyName,
    string? Ice, string? Rc, string? If, string? Cin, DateTime? BirthDate,
    string? Gender, string Phone, string? Phone2, string? Email,
    string? Address, string? City, string? Country, string? Notes,
    Guid? VatRateId, int PaymentDays, decimal CreditLimit,
    string? InsuranceName, string? InsurancePolicyNumber, decimal InsuranceRefundRate
) : IRequest<Result<Guid>>;

public record UpdateClientCommand(
    Guid Id, string Type, string FirstName, string LastName, string? CompanyName,
    string? Ice, string? Rc, string? If, string? Cin, DateTime? BirthDate,
    string? Gender, string Phone, string? Phone2, string? Email,
    string? Address, string? City, string? Country, string? Notes,
    Guid? VatRateId, int PaymentDays, decimal CreditLimit,
    string? InsuranceName, string? InsurancePolicyNumber, decimal InsuranceRefundRate,
    bool IsActive
) : IRequest<Result<Guid>>;

public record DeleteClientCommand(Guid Id) : IRequest<Result<bool>>;

// ============================================================
// CURRENCY
// ============================================================
public record CurrencyDto(
    Guid Id, string Code, string Name, string? Symbol, string? IsoCode,
    decimal ExchangeRateToBase, bool IsBaseCurrency, bool IsActive,
    DateTime? RateUpdatedAt
);

public record GetCurrenciesQuery(bool? IsActive) : IRequest<IReadOnlyList<CurrencyDto>>;

public record CreateCurrencyCommand(
    string Code, string Name, string? Symbol, string? IsoCode,
    decimal ExchangeRateToBase, bool IsBaseCurrency
) : IRequest<Result<Guid>>;

public record UpdateCurrencyCommand(
    Guid Id, string Code, string Name, string? Symbol, string? IsoCode,
    decimal ExchangeRateToBase, bool IsBaseCurrency, bool IsActive
) : IRequest<Result<Guid>>;

public record UpdateExchangeRateCommand(Guid Id, decimal NewRate) : IRequest<Result<bool>>;

// ============================================================
// FISCAL YEAR
// ============================================================
public record FiscalYearDto(
    Guid Id, int Year, DateTime StartDate, DateTime EndDate, string Status,
    decimal TotalRevenue, decimal TotalExpenses, decimal NetResult,
    DateTime? ClosedAt, string? ClosedBy
);

public record GetFiscalYearsQuery() : IRequest<IReadOnlyList<FiscalYearDto>>;

public record CreateFiscalYearCommand(
    int Year, DateTime StartDate, DateTime EndDate
) : IRequest<Result<Guid>>;

public record CloseFiscalYearCommand(Guid Id, string? Notes) : IRequest<Result<bool>>;
public record ReopenFiscalYearCommand(Guid Id) : IRequest<Result<bool>>;

// ============================================================
// COMPANY
// ============================================================
public record CompanyDto(
    Guid Id, string Name, string? TradeName, string? Ice, string? Rc, string? If,
    string? Patent, string? Phone, string? Email, string? Address, string? City,
    string? Country, string? BaseCurrencyName, string? BaseCurrencyCode,
    int CurrentFiscalYear, string? LogoPath
);

public record CreateCompanyCommand(
    string Name, string? TradeName, string? Ice, string? Rc, string? If,
    string? Patent, string? Phone, string? Email, string? Address, string? City,
    string? Country, Guid BaseCurrencyId
) : IRequest<Result<Guid>>;

public record UpdateCompanyCommand(
    Guid Id, string Name, string? TradeName, string? Ice, string? Rc, string? If,
    string? Patent, string? Phone, string? Email, string? Address, string? City,
    string? Country, int CurrentFiscalYear
) : IRequest<Result<Guid>>;

// ============================================================
// SETTINGS
// ============================================================
public record SettingDto(
    Guid Id, string Key, string Value, string? Category, string? Description,
    string DataType, bool IsReadOnly
);

public record UpsertSettingCommand(
    string Key, string Value, string? Category, string? Description, string DataType
) : IRequest<Result<bool>>;

public record GetSettingByKeyQuery(string Key) : IRequest<SettingDto?>;

// ============================================================
// PAGINATED QUERIES
// ============================================================
public record GetClientsWithPaginationQuery(
    string? SearchTerm, string? Type, bool? IsActive, int Page, int PageSize
) : IRequest<PagedResult<ClientDto>>;

public record GetClientByIdQuery(Guid Id) : IRequest<ClientDetailDto?>;

#pragma warning restore CS8618
