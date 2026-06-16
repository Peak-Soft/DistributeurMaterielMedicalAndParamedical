using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.MasterData.Categories.DTOs;
using DentalManager.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.MasterData.Categories.Commands;

#pragma warning disable CS8604, CS8602

// ============================================================
// MEASUREMENT UNIT HANDLERS
// ============================================================
public class CreateMeasurementUnitValidator : AbstractValidator<CreateMeasurementUnitCommand>
{
    public CreateMeasurementUnitValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DecimalPlaces).InclusiveBetween(0, 6);
    }
}

public class CreateMeasurementUnitHandler : IRequestHandler<CreateMeasurementUnitCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateMeasurementUnitHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context; _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(CreateMeasurementUnitCommand r, CancellationToken ct)
    {
        if (await _context.MeasurementUnits.AnyAsync(x => x.Code == r.Code, ct))
            return Result<Guid>.Failure("Code déjà utilisé");

        var entity = new MeasurementUnit
        {
            Code = r.Code, Name = r.Name, Symbol = r.Symbol, Description = r.Description,
            IsDecimal = r.IsDecimal, DecimalPlaces = r.DecimalPlaces,
            TenantId = _currentUser.TenantId ?? Guid.Empty
        };
        _context.MeasurementUnits.Add(entity);
        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);
        return Result<Guid>.Success(entity.Id);
    }
}

public class UpdateMeasurementUnitHandler : IRequestHandler<UpdateMeasurementUnitCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    public UpdateMeasurementUnitHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(UpdateMeasurementUnitCommand r, CancellationToken ct)
    {
        var e = await _context.MeasurementUnits.FindAsync(new[] { r.Id }, ct);
        if (e == null) return Result<Guid>.Failure("Unité introuvable");

        e.Code = r.Code; e.Name = r.Name; e.Symbol = r.Symbol;
        e.Description = r.Description; e.IsDecimal = r.IsDecimal;
        e.DecimalPlaces = r.DecimalPlaces; e.IsActive = r.IsActive;
        await _context.SaveChangesAsync(ct);
        return Result<Guid>.Success(e.Id);
    }
}

public class DeleteMeasurementUnitHandler : IRequestHandler<DeleteMeasurementUnitCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public DeleteMeasurementUnitHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<Result<bool>> Handle(DeleteMeasurementUnitCommand r, CancellationToken ct)
    {
        var e = await _context.MeasurementUnits.FindAsync(new[] { r.Id }, ct);
        if (e == null) return Result<bool>.Failure("Unité introuvable");

        if (await _context.StockItems.AnyAsync(x => x.UnitId == r.Id, ct))
            return Result<bool>.Failure("Impossible de supprimer : des articles utilisent cette unité");

        e.IsDeleted = true; e.DeletedAt = DateTime.UtcNow; e.DeletedBy = _currentUser.UserId.ToString();
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}

public class GetMeasurementUnitsHandler : IRequestHandler<GetMeasurementUnitsQuery, IReadOnlyList<MeasurementUnitDto>>
{
    private readonly IApplicationDbContext _context;
    public GetMeasurementUnitsHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<MeasurementUnitDto>> Handle(GetMeasurementUnitsQuery r, CancellationToken ct)
    {
        var q = _context.MeasurementUnits.Where(x => !x.IsDeleted).AsQueryable();
        if (r.IsActive.HasValue) q = q.Where(x => x.IsActive == r.IsActive);
        var list = await q.OrderBy(x => x.Name).ToListAsync(ct);
        return list.Select(x => new MeasurementUnitDto(x.Id, x.Code, x.Name, x.Symbol, x.Description, x.IsDecimal, x.DecimalPlaces, x.IsActive)).ToList();
    }
}

// ============================================================
// PACKAGING HANDLERS
// ============================================================
public class CreatePackagingValidator : AbstractValidator<CreatePackagingCommand>
{
    public CreatePackagingValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.UnitsPerPackage).GreaterThan(0);
    }
}

public class CreatePackagingHandler : IRequestHandler<CreatePackagingCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public CreatePackagingHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<Result<Guid>> Handle(CreatePackagingCommand r, CancellationToken ct)
    {
        if (await _context.Packagings.AnyAsync(x => x.Code == r.Code, ct))
            return Result<Guid>.Failure("Code déjà utilisé");

        var entity = new Packaging
        {
            Code = r.Code, Name = r.Name, Description = r.Description,
            UnitsPerPackage = r.UnitsPerPackage, PackageWeight = r.PackageWeight,
            TenantId = _currentUser.TenantId ?? Guid.Empty
        };
        _context.Packagings.Add(entity);
        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);
        return Result<Guid>.Success(entity.Id);
    }
}

public class UpdatePackagingHandler : IRequestHandler<UpdatePackagingCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    public UpdatePackagingHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(UpdatePackagingCommand r, CancellationToken ct)
    {
        var e = await _context.Packagings.FindAsync(new[] { r.Id }, ct);
        if (e == null) return Result<Guid>.Failure("Conditionnement introuvable");

        e.Code = r.Code; e.Name = r.Name; e.Description = r.Description;
        e.UnitsPerPackage = r.UnitsPerPackage; e.PackageWeight = r.PackageWeight;
        e.IsActive = r.IsActive;
        await _context.SaveChangesAsync(ct);
        return Result<Guid>.Success(e.Id);
    }
}

public class DeletePackagingHandler : IRequestHandler<DeletePackagingCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public DeletePackagingHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<Result<bool>> Handle(DeletePackagingCommand r, CancellationToken ct)
    {
        var e = await _context.Packagings.FindAsync(new[] { r.Id }, ct);
        if (e == null) return Result<bool>.Failure("Conditionnement introuvable");

        if (await _context.StockItems.AnyAsync(x => x.PackagingId == r.Id, ct))
            return Result<bool>.Failure("Impossible de supprimer : des articles utilisent ce conditionnement");

        e.IsDeleted = true; e.DeletedAt = DateTime.UtcNow; e.DeletedBy = _currentUser.UserId.ToString();
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}

public class GetPackagingsHandler : IRequestHandler<GetPackagingsQuery, IReadOnlyList<PackagingDto>>
{
    private readonly IApplicationDbContext _context;
    public GetPackagingsHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<PackagingDto>> Handle(GetPackagingsQuery r, CancellationToken ct)
    {
        var q = _context.Packagings.Where(x => !x.IsDeleted).AsQueryable();
        if (r.IsActive.HasValue) q = q.Where(x => x.IsActive == r.IsActive);
        var list = await q.OrderBy(x => x.Name).ToListAsync(ct);
        return list.Select(x => new PackagingDto(x.Id, x.Code, x.Name, x.Description, x.UnitsPerPackage, x.PackageWeight, x.IsActive)).ToList();
    }
}

// ============================================================
// CURRENCY HANDLERS
// ============================================================
public class CreateCurrencyValidator : AbstractValidator<CreateCurrencyCommand>
{
    public CreateCurrencyValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ExchangeRateToBase).GreaterThan(0);
    }
}

public class CreateCurrencyHandler : IRequestHandler<CreateCurrencyCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public CreateCurrencyHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<Result<Guid>> Handle(CreateCurrencyCommand r, CancellationToken ct)
    {
        if (await _context.Currencies.AnyAsync(x => x.Code == r.Code, ct))
            return Result<Guid>.Failure("Code devise déjà utilisé");

        if (r.IsBaseCurrency)
        {
            var existing = await _context.Currencies.Where(x => x.IsBaseCurrency && !x.IsDeleted).ToListAsync(ct);
            foreach (var c in existing) c.IsBaseCurrency = false;
        }

        var entity = new Currency
        {
            Code = r.Code, Name = r.Name, Symbol = r.Symbol, IsoCode = r.IsoCode,
            ExchangeRateToBase = r.ExchangeRateToBase, IsBaseCurrency = r.IsBaseCurrency,
            RateUpdatedAt = DateTime.UtcNow, TenantId = _currentUser.TenantId ?? Guid.Empty
        };
        _context.Currencies.Add(entity);
        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);
        return Result<Guid>.Success(entity.Id);
    }
}

public class UpdateCurrencyHandler : IRequestHandler<UpdateCurrencyCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    public UpdateCurrencyHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(UpdateCurrencyCommand r, CancellationToken ct)
    {
        var e = await _context.Currencies.FindAsync(new[] { r.Id }, ct);
        if (e == null) return Result<Guid>.Failure("Devise introuvable");

        if (r.IsBaseCurrency && !e.IsBaseCurrency)
        {
            var others = await _context.Currencies.Where(x => x.Id != r.Id && x.IsBaseCurrency && !x.IsDeleted).ToListAsync(ct);
            foreach (var c in others) c.IsBaseCurrency = false;
        }

        e.Code = r.Code; e.Name = r.Name; e.Symbol = r.Symbol; e.IsoCode = r.IsoCode;
        e.ExchangeRateToBase = r.ExchangeRateToBase; e.IsBaseCurrency = r.IsBaseCurrency;
        e.IsActive = r.IsActive;
        await _context.SaveChangesAsync(ct);
        return Result<Guid>.Success(e.Id);
    }
}

public class UpdateExchangeRateHandler : IRequestHandler<UpdateExchangeRateCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public UpdateExchangeRateHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<Result<bool>> Handle(UpdateExchangeRateCommand r, CancellationToken ct)
    {
        var e = await _context.Currencies.FindAsync(new[] { r.Id }, ct);
        if (e == null) return Result<bool>.Failure("Devise introuvable");

        e.ExchangeRateToBase = r.NewRate;
        e.RateUpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);
        return Result<bool>.Success(true);
    }
}

public class GetCurrenciesHandler : IRequestHandler<GetCurrenciesQuery, IReadOnlyList<CurrencyDto>>
{
    private readonly IApplicationDbContext _context;
    public GetCurrenciesHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<CurrencyDto>> Handle(GetCurrenciesQuery r, CancellationToken ct)
    {
        var q = _context.Currencies.Where(x => !x.IsDeleted).AsQueryable();
        if (r.IsActive.HasValue) q = q.Where(x => x.IsActive == r.IsActive);
        var list = await q.OrderBy(x => x.Code).ToListAsync(ct);
        return list.Select(x => new CurrencyDto(x.Id, x.Code, x.Name, x.Symbol, x.IsoCode, x.ExchangeRateToBase, x.IsBaseCurrency, x.IsActive, x.RateUpdatedAt)).ToList();
    }
}

// ============================================================
// VAT RATE HANDLERS
// ============================================================
public class CreateVatRateValidator : AbstractValidator<CreateVatRateCommand>
{
    public CreateVatRateValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Rate).InclusiveBetween(0, 1);
    }
}

public class CreateVatRateHandler : IRequestHandler<CreateVatRateCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public CreateVatRateHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<Result<Guid>> Handle(CreateVatRateCommand r, CancellationToken ct)
    {
        if (await _context.VatRates.AnyAsync(x => x.Code == r.Code, ct))
            return Result<Guid>.Failure("Code TVA déjà utilisé");

        if (r.IsDefault)
        {
            var existing = await _context.VatRates.Where(x => x.IsDefault && !x.IsDeleted).ToListAsync(ct);
            foreach (var v in existing) v.IsDefault = false;
        }

        var entity = new VatRate
        {
            Code = r.Code, Name = r.Name, Rate = r.Rate,
            Description = r.Description, IsDefault = r.IsDefault,
            TenantId = _currentUser.TenantId ?? Guid.Empty
        };
        _context.VatRates.Add(entity);
        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);
        return Result<Guid>.Success(entity.Id);
    }
}

public class UpdateVatRateHandler : IRequestHandler<UpdateVatRateCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    public UpdateVatRateHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(UpdateVatRateCommand r, CancellationToken ct)
    {
        var e = await _context.VatRates.FindAsync(new[] { r.Id }, ct);
        if (e == null) return Result<Guid>.Failure("Taux TVA introuvable");

        if (r.IsDefault && !e.IsDefault)
        {
            var existing = await _context.VatRates.Where(x => x.Id != r.Id && x.IsDefault && !x.IsDeleted).ToListAsync(ct);
            foreach (var v in existing) v.IsDefault = false;
        }

        e.Code = r.Code; e.Name = r.Name; e.Rate = r.Rate;
        e.Description = r.Description; e.IsDefault = r.IsDefault; e.IsActive = r.IsActive;
        await _context.SaveChangesAsync(ct);
        return Result<Guid>.Success(e.Id);
    }
}

public class GetVatRatesHandler : IRequestHandler<GetVatRatesQuery, IReadOnlyList<VatRateDto>>
{
    private readonly IApplicationDbContext _context;
    public GetVatRatesHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<VatRateDto>> Handle(GetVatRatesQuery r, CancellationToken ct)
    {
        var q = _context.VatRates.Where(x => !x.IsDeleted).AsQueryable();
        if (r.IsActive.HasValue) q = q.Where(x => x.IsActive == r.IsActive);
        var list = await q.OrderBy(x => x.Rate).ToListAsync(ct);
        return list.Select(x => new VatRateDto(x.Id, x.Code, x.Name, x.Rate, x.Description, x.IsDefault, x.IsActive)).ToList();
    }
}

// ============================================================
// FISCAL YEAR HANDLERS
// ============================================================
public class CreateFiscalYearValidator : AbstractValidator<CreateFiscalYearCommand>
{
    public CreateFiscalYearValidator()
    {
        RuleFor(x => x.Year).InclusiveBetween(2000, 2100);
        RuleFor(x => x.StartDate).LessThan(x => x.EndDate);
    }
}

public class CreateFiscalYearHandler : IRequestHandler<CreateFiscalYearCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public CreateFiscalYearHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<Result<Guid>> Handle(CreateFiscalYearCommand r, CancellationToken ct)
    {
        if (await _context.FiscalYears.AnyAsync(x => x.Year == r.Year, ct))
            return Result<Guid>.Failure($"Exercice {r.Year} existe déjà");

        var entity = new FiscalYear
        {
            Year = r.Year, StartDate = r.StartDate, EndDate = r.EndDate,
            TenantId = _currentUser.TenantId ?? Guid.Empty
        };
        _context.FiscalYears.Add(entity);
        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);
        return Result<Guid>.Success(entity.Id);
    }
}

public class CloseFiscalYearHandler : IRequestHandler<CloseFiscalYearCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public CloseFiscalYearHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<Result<bool>> Handle(CloseFiscalYearCommand r, CancellationToken ct)
    {
        var e = await _context.FiscalYears.FindAsync(new[] { r.Id }, ct);
        if (e == null) return Result<bool>.Failure("Exercice introuvable");
        if (e.Status == "Clôturé") return Result<bool>.Failure("Exercice déjà clôturé");

        // Calculer les résultats de l'exercice
        var movements = await _context.CashMovements
            .Where(x => x.TenantId == e.TenantId && x.CreatedAt >= e.StartDate && x.CreatedAt <= e.EndDate && !x.IsDeleted)
            .ToListAsync(ct);

        e.TotalRevenue = movements.Where(x => x.MovementType.ToString() == "Entrée").Sum(x => x.Amount);
        e.TotalExpenses = Math.Abs(movements.Where(x => x.MovementType.ToString() == "Sortie").Sum(x => x.Amount));
        e.Status = "Clôturé";
        e.ClosingNotes = r.Notes;
        e.ClosedAt = DateTime.UtcNow;
        e.ClosedBy = _currentUser.UserName;
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}

public class ReopenFiscalYearHandler : IRequestHandler<ReopenFiscalYearCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public ReopenFiscalYearHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<Result<bool>> Handle(ReopenFiscalYearCommand r, CancellationToken ct)
    {
        var e = await _context.FiscalYears.FindAsync(new[] { r.Id }, ct);
        if (e == null) return Result<bool>.Failure("Exercice introuvable");

        e.Status = "Ouvert";
        e.ClosedAt = null; e.ClosedBy = null;
        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);
        return Result<bool>.Success(true);
    }
}

public class GetFiscalYearsHandler : IRequestHandler<GetFiscalYearsQuery, IReadOnlyList<FiscalYearDto>>
{
    private readonly IApplicationDbContext _context;
    public GetFiscalYearsHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<FiscalYearDto>> Handle(GetFiscalYearsQuery r, CancellationToken ct)
    {
        var list = await _context.FiscalYears
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.Year)
            .ToListAsync(ct);
        return list.Select(x => new FiscalYearDto(x.Id, x.Year, x.StartDate, x.EndDate, x.Status, x.TotalRevenue, x.TotalExpenses, x.NetResult, x.ClosedAt, x.ClosedBy)).ToList();
    }
}

// ============================================================
// COMPANY HANDLERS
// ============================================================
public class CreateCompanyValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateCompanyValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.BaseCurrencyId).NotEmpty();
    }
}

public class CreateCompanyHandler : IRequestHandler<CreateCompanyCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public CreateCompanyHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<Result<Guid>> Handle(CreateCompanyCommand r, CancellationToken ct)
    {
        var entity = new Company
        {
            Name = r.Name, TradeName = r.TradeName, Ice = r.Ice, Rc = r.Rc, If = r.If,
            Patent = r.Patent, Phone = r.Phone, Email = r.Email, Address = r.Address,
            City = r.City, Country = r.Country ?? "Maroc",
            BaseCurrencyId = r.BaseCurrencyId,
            TenantId = _currentUser.TenantId ?? Guid.Empty
        };
        _context.Companies.Add(entity);
        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);
        return Result<Guid>.Success(entity.Id);
    }
}

public class UpdateCompanyHandler : IRequestHandler<UpdateCompanyCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    public UpdateCompanyHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(UpdateCompanyCommand r, CancellationToken ct)
    {
        var e = await _context.Companies.FindAsync(new[] { r.Id }, ct);
        if (e == null) return Result<Guid>.Failure("Société introuvable");

        e.Name = r.Name; e.TradeName = r.TradeName; e.Ice = r.Ice; e.Rc = r.Rc;
        e.If = r.If; e.Patent = r.Patent; e.Phone = r.Phone; e.Email = r.Email;
        e.Address = r.Address; e.City = r.City; e.Country = r.Country;
        e.CurrentFiscalYear = r.CurrentFiscalYear;
        await _context.SaveChangesAsync(ct);
        return Result<Guid>.Success(e.Id);
    }
}

// ============================================================
// SETTINGS HANDLERS
// ============================================================
public class UpsertSettingHandler : IRequestHandler<UpsertSettingCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public UpsertSettingHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<Result<bool>> Handle(UpsertSettingCommand r, CancellationToken ct)
    {
        var existing = await _context.Settings
            .FirstOrDefaultAsync(x => x.Key == r.Key && x.TenantId == (_currentUser.TenantId ?? Guid.Empty), ct);

        if (existing != null)
        {
            if (existing.IsReadOnly) return Result<bool>.Failure("Paramètre en lecture seule");
            existing.Value = r.Value;
            existing.Category = r.Category;
            existing.Description = r.Description;
            existing.DataType = r.DataType;
        }
        else
        {
            var setting = new Setting
            {
                Key = r.Key, Value = r.Value, Category = r.Category,
                Description = r.Description, DataType = r.DataType,
                TenantId = _currentUser.TenantId ?? Guid.Empty
            };
            _context.Settings.Add(setting);
        }

        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);
        return Result<bool>.Success(true);
    }
}

public class GetSettingByKeyHandler : IRequestHandler<GetSettingByKeyQuery, SettingDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public GetSettingByKeyHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<SettingDto?> Handle(GetSettingByKeyQuery r, CancellationToken ct)
    {
        var e = await _context.Settings
            .FirstOrDefaultAsync(x => x.Key == r.Key && !x.IsDeleted && x.TenantId == (_currentUser.TenantId ?? Guid.Empty), ct);
        if (e == null) return null;
        return new SettingDto(e.Id, e.Key, e.Value, e.Category, e.Description, e.DataType, e.IsReadOnly);
    }
}

// ============================================================
// CLIENT HANDLERS
// ============================================================
public class CreateClientValidator : AbstractValidator<CreateClientCommand>
{
    public CreateClientValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Type).NotEmpty().MaximumLength(20);
        RuleFor(x => x.CreditLimit).GreaterThanOrEqualTo(0);
        RuleFor(x => x.InsuranceRefundRate).InclusiveBetween(0, 100);
    }
}

public class CreateClientHandler : IRequestHandler<CreateClientCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public CreateClientHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<Result<Guid>> Handle(CreateClientCommand r, CancellationToken ct)
    {
        // Générer code auto
        var counter = await _context.Counters.FirstOrDefaultAsync(x => x.Type == "CLI" && x.Year == DateTime.Now.Year, ct)
            ?? new Counter { Type = "CLI", Prefix = "CLI", CurrentValue = 0, Padding = 5, ResetAnnually = true, Year = DateTime.Now.Year, TenantId = _currentUser.TenantId ?? Guid.Empty };
        counter.CurrentValue++;
        if (!await _context.Counters.AnyAsync(x => x.Id == counter.Id, ct)) _context.Counters.Add(counter);

        var code = $"{counter.Prefix}-{counter.CurrentValue.ToString().PadLeft(counter.Padding, '0')}";

        var entity = new Client
        {
            Code = code, Type = r.Type, FirstName = r.FirstName, LastName = r.LastName,
            CompanyName = r.CompanyName, Ice = r.Ice, Rc = r.Rc, If = r.If, Cin = r.Cin,
            BirthDate = r.BirthDate, Gender = r.Gender, Phone = r.Phone, Phone2 = r.Phone2,
            Email = r.Email, Address = r.Address, City = r.City, Country = r.Country ?? "Maroc",
            Notes = r.Notes, VatRateId = r.VatRateId, PaymentDays = r.PaymentDays,
            CreditLimit = r.CreditLimit, InsuranceName = r.InsuranceName,
            InsurancePolicyNumber = r.InsurancePolicyNumber, InsuranceRefundRate = r.InsuranceRefundRate,
            TenantId = _currentUser.TenantId ?? Guid.Empty
        };

        _context.Clients.Add(entity);
        await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);
        return Result<Guid>.Success(entity.Id);
    }
}

public class UpdateClientHandler : IRequestHandler<UpdateClientCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    public UpdateClientHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(UpdateClientCommand r, CancellationToken ct)
    {
        var e = await _context.Clients.FindAsync(new[] { r.Id }, ct);
        if (e == null) return Result<Guid>.Failure("Client introuvable");

        e.Type = r.Type; e.FirstName = r.FirstName; e.LastName = r.LastName;
        e.CompanyName = r.CompanyName; e.Ice = r.Ice; e.Rc = r.Rc; e.If = r.If; e.Cin = r.Cin;
        e.BirthDate = r.BirthDate; e.Gender = r.Gender; e.Phone = r.Phone; e.Phone2 = r.Phone2;
        e.Email = r.Email; e.Address = r.Address; e.City = r.City; e.Country = r.Country;
        e.Notes = r.Notes; e.VatRateId = r.VatRateId; e.PaymentDays = r.PaymentDays;
        e.CreditLimit = r.CreditLimit; e.InsuranceName = r.InsuranceName;
        e.InsurancePolicyNumber = r.InsurancePolicyNumber; e.InsuranceRefundRate = r.InsuranceRefundRate;
        e.IsActive = r.IsActive;
        await _context.SaveChangesAsync(ct);
        return Result<Guid>.Success(e.Id);
    }
}

public class DeleteClientHandler : IRequestHandler<DeleteClientCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    public DeleteClientHandler(IApplicationDbContext context, ICurrentUserService cu) { _context = context; _currentUser = cu; }

    public async Task<Result<bool>> Handle(DeleteClientCommand r, CancellationToken ct)
    {
        var e = await _context.Clients.FindAsync(new[] { r.Id }, ct);
        if (e == null) return Result<bool>.Failure("Client introuvable");

        if (e.OutstandingBalance > 0)
            return Result<bool>.Failure($"Impossible : client a un solde impayé de {e.OutstandingBalance:N2}");

        e.IsDeleted = true; e.DeletedAt = DateTime.UtcNow; e.DeletedBy = _currentUser.UserId.ToString();
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}

public class GetClientsWithPaginationHandler : IRequestHandler<GetClientsWithPaginationQuery, PagedResult<ClientDto>>
{
    private readonly IApplicationDbContext _context;
    public GetClientsWithPaginationHandler(IApplicationDbContext context) => _context = context;

    public async Task<PagedResult<ClientDto>> Handle(GetClientsWithPaginationQuery r, CancellationToken ct)
    {
        var q = _context.Clients.Where(x => !x.IsDeleted).AsQueryable();

        if (!string.IsNullOrWhiteSpace(r.SearchTerm))
        {
            var s = r.SearchTerm.ToLower();
            q = q.Where(x => x.Code.ToLower().Contains(s) || x.FirstName.ToLower().Contains(s)
                || x.LastName.ToLower().Contains(s) || x.Phone.Contains(s) || (x.Email != null && x.Email.ToLower().Contains(s)));
        }
        if (!string.IsNullOrWhiteSpace(r.Type)) q = q.Where(x => x.Type == r.Type);
        if (r.IsActive.HasValue) q = q.Where(x => x.IsActive == r.IsActive);

        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAt)
            .Skip((r.Page - 1) * r.PageSize).Take(r.PageSize).ToListAsync(ct);

        var dtos = items.Select(x => new ClientDto(x.Id, x.Code, x.Type, x.FirstName, x.LastName,
            x.CompanyName, x.Ice, x.Phone, x.Email, x.City, x.Country, x.IsActive,
            x.TotalPurchases, x.OutstandingBalance, x.LastPurchaseDate, null!)).ToList();

        return new PagedResult<ClientDto>(dtos, total, r.Page, r.PageSize);
    }
}

public class GetClientByIdHandler : IRequestHandler<GetClientByIdQuery, ClientDetailDto?>
{
    private readonly IApplicationDbContext _context;
    public GetClientByIdHandler(IApplicationDbContext context) => _context = context;

    public async Task<ClientDetailDto?> Handle(GetClientByIdQuery r, CancellationToken ct)
    {
        var x = await _context.Clients.FirstOrDefaultAsync(c => c.Id == r.Id && !c.IsDeleted, ct);
        if (x == null) return null;
        return new ClientDetailDto(x.Id, x.Code, x.Type, x.FirstName, x.LastName, x.CompanyName,
            x.Ice, x.Rc, x.If, x.Cin, x.BirthDate, x.Gender, x.Phone, x.Phone2, x.Email,
            x.Address, x.City, x.Country, x.Notes, x.VatRateId, null,
            0m, x.PaymentDays, x.CreditLimit,
            x.InsuranceName, x.InsurancePolicyNumber, x.InsuranceRefundRate,
            x.IsActive, x.TotalPurchases, x.OutstandingBalance, x.LastPurchaseDate,
            x.CreatedAt, x.CreatedBy);
    }
}

#pragma warning restore CS8604, CS8602