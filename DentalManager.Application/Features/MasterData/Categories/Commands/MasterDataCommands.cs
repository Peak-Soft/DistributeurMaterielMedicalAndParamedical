using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.MasterData.Categories.DTOs;
using DentalManager.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.MasterData.Categories.Commands;

public static class MasterDataCommands
{
    // ===== Stock Category Validators =====
    public class CreateStockCategoryValidator : AbstractValidator<CreateStockCategoryCommand>
    {
        public CreateStockCategoryValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        }
    }

    // ===== Stock Category Handlers =====
    public class CreateStockCategoryHandler : IRequestHandler<CreateStockCategoryCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public CreateStockCategoryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(CreateStockCategoryCommand request, CancellationToken ct)
        {
            var exists = await _context.StockCategories.AnyAsync(x => x.Code == request.Code, ct);
            if (exists) return Result<Guid>.Failure("Code déjà utilisé");

            var category = new StockCategory
            {
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                Color = request.Color,
                IsActive = true,
                TenantId = _currentUser.TenantId ?? Guid.Empty
            };

            _context.StockCategories.Add(category);
            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(category.Id);
        }
    }

    public class UpdateStockCategoryHandler : IRequestHandler<UpdateStockCategoryCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;

        public UpdateStockCategoryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Guid>> Handle(UpdateStockCategoryCommand request, CancellationToken ct)
        {
            var category = await _context.StockCategories.FindAsync(new object[] { request.Id }, ct);
            if (category == null) return Result<Guid>.Failure("Catégorie introuvable");

            category.Code = request.Code;
            category.Name = request.Name;
            category.Description = request.Description;
            category.Color = request.Color;
            category.IsActive = request.IsActive;

            await _context.SaveChangesAsync(ct);
            return Result<Guid>.Success(category.Id);
        }
    }

    // ===== Act Category Handlers =====
    public class CreateActCategoryHandler : IRequestHandler<CreateActCategoryCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public CreateActCategoryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(CreateActCategoryCommand request, CancellationToken ct)
        {
            var exists = await _context.ActCategories.AnyAsync(x => x.Code == request.Code, ct);
            if (exists) return Result<Guid>.Failure("Code déjà utilisé");

            var category = new ActCategory
            {
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                Color = request.Color,
                IsActive = true,
                TenantId = _currentUser.TenantId ?? Guid.Empty
            };

            _context.ActCategories.Add(category);
            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(category.Id);
        }
    }

    public class UpdateActCategoryHandler : IRequestHandler<UpdateActCategoryCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;

        public UpdateActCategoryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Guid>> Handle(UpdateActCategoryCommand request, CancellationToken ct)
        {
            var category = await _context.ActCategories.FindAsync(new object[] { request.Id }, ct);
            if (category == null) return Result<Guid>.Failure("Catégorie introuvable");

            category.Code = request.Code;
            category.Name = request.Name;
            category.Description = request.Description;
            category.Color = request.Color;
            category.IsActive = request.IsActive;

            await _context.SaveChangesAsync(ct);
            return Result<Guid>.Success(category.Id);
        }
    }

    // ===== Expense Category Handlers =====
    public class CreateExpenseCategoryHandler : IRequestHandler<CreateExpenseCategoryCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public CreateExpenseCategoryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(CreateExpenseCategoryCommand request, CancellationToken ct)
        {
            var exists = await _context.ExpenseCategories.AnyAsync(x => x.Code == request.Code, ct);
            if (exists) return Result<Guid>.Failure("Code déjà utilisé");

            var category = new ExpenseCategory
            {
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                IsActive = true,
                TenantId = _currentUser.TenantId ?? Guid.Empty
            };

            _context.ExpenseCategories.Add(category);
            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(category.Id);
        }
    }

    public class UpdateExpenseCategoryHandler : IRequestHandler<UpdateExpenseCategoryCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;

        public UpdateExpenseCategoryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Guid>> Handle(UpdateExpenseCategoryCommand request, CancellationToken ct)
        {
            var category = await _context.ExpenseCategories.FindAsync(new object[] { request.Id }, ct);
            if (category == null) return Result<Guid>.Failure("Catégorie introuvable");

            category.Code = request.Code;
            category.Name = request.Name;
            category.Description = request.Description;
            category.IsActive = request.IsActive;

            await _context.SaveChangesAsync(ct);
            return Result<Guid>.Success(category.Id);
        }
    }

    // ===== Act Handlers =====
    public class CreateActHandler : IRequestHandler<CreateActCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public CreateActHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(CreateActCommand request, CancellationToken ct)
        {
            var exists = await _context.Acts.AnyAsync(x => x.Code == request.Code, ct);
            if (exists) return Result<Guid>.Failure("Code déjà utilisé");

            var act = new Act
            {
                Code = request.Code,
                Name = request.Name,
                CategoryId = request.CategoryId,
                DefaultPrice = request.DefaultPrice,
                VatRate = request.VatRate,
                Description = request.Description,
                IsActive = true,
                TenantId = _currentUser.TenantId ?? Guid.Empty
            };

            _context.Acts.Add(act);
            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(act.Id);
        }
    }

    public class UpdateActHandler : IRequestHandler<UpdateActCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;

        public UpdateActHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Guid>> Handle(UpdateActCommand request, CancellationToken ct)
        {
            var act = await _context.Acts.FindAsync(new object[] { request.Id }, ct);
            if (act == null) return Result<Guid>.Failure("Acte introuvable");

            act.Code = request.Code;
            act.Name = request.Name;
            act.CategoryId = request.CategoryId;
            act.DefaultPrice = request.DefaultPrice;
            act.VatRate = request.VatRate;
            act.Description = request.Description;
            act.IsActive = request.IsActive;

            await _context.SaveChangesAsync(ct);
            return Result<Guid>.Success(act.Id);
        }
    }

    // ===== Supplier Handlers =====
    public class CreateSupplierHandler : IRequestHandler<CreateSupplierCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public CreateSupplierHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(CreateSupplierCommand request, CancellationToken ct)
        {
            var exists = await _context.Suppliers.AnyAsync(x => x.Code == request.Code, ct);
            if (exists) return Result<Guid>.Failure("Code déjà utilisé");

            var supplier = new Supplier
            {
                Code = request.Code,
                Name = request.Name,
                ContactPerson = request.ContactPerson,
                Phone = request.Phone,
                Email = request.Email,
                Address = request.Address,
                TaxId = request.TaxId,
                PaymentTerms = request.PaymentTerms,
                IsActive = true,
                TenantId = _currentUser.TenantId ?? Guid.Empty
            };

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(supplier.Id);
        }
    }

    public class UpdateSupplierHandler : IRequestHandler<UpdateSupplierCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;

        public UpdateSupplierHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Guid>> Handle(UpdateSupplierCommand request, CancellationToken ct)
        {
            var supplier = await _context.Suppliers.FindAsync(new object[] { request.Id }, ct);
            if (supplier == null) return Result<Guid>.Failure("Fournisseur introuvable");

            supplier.Code = request.Code;
            supplier.Name = request.Name;
            supplier.ContactPerson = request.ContactPerson;
            supplier.Phone = request.Phone;
            supplier.Email = request.Email;
            supplier.Address = request.Address;
            supplier.TaxId = request.TaxId;
            supplier.PaymentTerms = request.PaymentTerms;
            supplier.IsActive = request.IsActive;

            await _context.SaveChangesAsync(ct);
            return Result<Guid>.Success(supplier.Id);
        }
    }
}

public static class MasterDataQueries
{
    public class GetStockCategoriesHandler : IRequestHandler<GetStockCategoriesQuery, IReadOnlyList<StockCategoryDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetStockCategoriesHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<StockCategoryDto>> Handle(GetStockCategoriesQuery request, CancellationToken ct)
        {
            var query = _context.StockCategories.Where(x => !x.IsDeleted).AsQueryable();

            if (request.IsActive.HasValue)
                query = query.Where(x => x.IsActive == request.IsActive);

            var categories = await query.Include(x => x.StockItems.Where(s => !s.IsDeleted))
                .OrderBy(x => x.Name)
                .ToListAsync(ct);

            return categories.Select(x => new StockCategoryDto(
                x.Id, x.Code, x.Name, x.Description, x.Color,
                x.StockItems.Count, x.IsActive
            )).ToList();
        }
    }

    public class GetActCategoriesHandler : IRequestHandler<GetActCategoriesQuery, IReadOnlyList<ActCategoryDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetActCategoriesHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<ActCategoryDto>> Handle(GetActCategoriesQuery request, CancellationToken ct)
        {
            var query = _context.ActCategories.Where(x => !x.IsDeleted).AsQueryable();

            if (request.IsActive.HasValue)
                query = query.Where(x => x.IsActive == request.IsActive);

            var categories = await query.Include(x => x.Acts.Where(a => !a.IsDeleted))
                .OrderBy(x => x.Name)
                .ToListAsync(ct);

            return categories.Select(x => new ActCategoryDto(
                x.Id, x.Code, x.Name, x.Description, x.Color,
                x.Acts.Count, x.IsActive
            )).ToList();
        }
    }

    public class GetExpenseCategoriesHandler : IRequestHandler<GetExpenseCategoriesQuery, IReadOnlyList<ExpenseCategoryDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetExpenseCategoriesHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<ExpenseCategoryDto>> Handle(GetExpenseCategoriesQuery request, CancellationToken ct)
        {
            var query = _context.ExpenseCategories.Where(x => !x.IsDeleted).AsQueryable();

            if (request.IsActive.HasValue)
                query = query.Where(x => x.IsActive == request.IsActive);

            var categories = await query.OrderBy(x => x.Name).ToListAsync(ct);

            return categories.Select(x => new ExpenseCategoryDto(
                x.Id, x.Code, x.Name, x.Description, x.IsActive
            )).ToList();
        }
    }

    public class GetActsWithPaginationHandler : IRequestHandler<GetActsWithPaginationQuery, PagedResult<ActDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetActsWithPaginationHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<ActDto>> Handle(GetActsWithPaginationQuery request, CancellationToken ct)
        {
            var query = _context.Acts
                .Include(x => x.Category)
                .Where(x => !x.IsDeleted)
                .AsQueryable();

            if (request.CategoryId.HasValue)
                query = query.Where(x => x.CategoryId == request.CategoryId);

            if (request.IsActive.HasValue)
                query = query.Where(x => x.IsActive == request.IsActive);

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.Name)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var dtos = items.Select(x => new ActDto(
                x.Id, x.Code, x.Name, x.Category?.Name ?? "",
                x.DefaultPrice, x.VatRate, x.Description, x.IsActive
            )).ToList();

            return new PagedResult<ActDto>(dtos, total, request.Page, request.PageSize);
        }
    }

    public class GetSuppliersWithPaginationHandler : IRequestHandler<GetSuppliersWithPaginationQuery, PagedResult<SupplierDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetSuppliersWithPaginationHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<SupplierDto>> Handle(GetSuppliersWithPaginationQuery request, CancellationToken ct)
        {
            var query = _context.Suppliers.Where(x => !x.IsDeleted).AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.ToLower();
                query = query.Where(x =>
                    x.Code.ToLower().Contains(search) ||
                    x.Name.ToLower().Contains(search));
            }

            if (request.IsActive.HasValue)
                query = query.Where(x => x.IsActive == request.IsActive);

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.Name)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var dtos = items.Select(x => new SupplierDto(
                x.Id, x.Code, x.Name, x.ContactPerson, x.Phone, x.Email,
                x.Address, x.TaxId, x.PaymentTerms, x.IsActive
            )).ToList();

            return new PagedResult<SupplierDto>(dtos, total, request.Page, request.PageSize);
        }
    }
}
