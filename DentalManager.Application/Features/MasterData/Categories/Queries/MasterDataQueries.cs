using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.MasterData.Categories.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.MasterData.Categories.Queries;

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
