using DentalManager.Application.Common.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Infrastructure.Repositories;

public class StockRepository
{
    private readonly ApplicationDbContext _context;

    public StockRepository(ApplicationDbContext context) => _context = context;

    // StockItem
    public async Task<StockItem?> GetStockItemByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.StockItems.FindAsync(new object[] { id }, ct);

    public async Task<StockItem?> GetStockItemByCodeAsync(string code, CancellationToken ct = default)
        => await _context.StockItems.FirstOrDefaultAsync(e => e.Code == code, ct);

    public async Task<IReadOnlyList<StockItem>> GetAllStockItemsAsync(CancellationToken ct = default)
        => await _context.StockItems.ToListAsync(ct);

    public async Task<IReadOnlyList<StockItem>> GetLowStockItemsAsync(CancellationToken ct = default)
        => await _context.StockItems.Where(e => e.CurrentStock <= e.ReorderLevel).ToListAsync(ct);

    public async Task<StockItem> AddStockItemAsync(StockItem entity, CancellationToken ct = default)
    {
        await _context.StockItems.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateStockItemAsync(StockItem entity, CancellationToken ct = default)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync(ct);
    }

    // StockBatch
    public async Task<IReadOnlyList<StockBatch>> GetBatchesByStockItemIdAsync(Guid stockItemId, CancellationToken ct = default)
        => await _context.StockBatches.Where(e => e.StockItemId == stockItemId).ToListAsync(ct);

    public async Task<IReadOnlyList<StockBatch>> GetExpiringBatchesAsync(int daysAhead, CancellationToken ct = default)
    {
        var cutoff = DateTime.UtcNow.AddDays(daysAhead);
        return await _context.StockBatches
            .Where(e => e.ExpirationDate <= cutoff && e.ExpirationDate > DateTime.UtcNow)
            .OrderBy(e => e.ExpirationDate)
            .ToListAsync(ct);
    }

    public async Task<StockBatch> AddStockBatchAsync(StockBatch entity, CancellationToken ct = default)
    {
        await _context.StockBatches.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    // StockMovement
    public async Task<IReadOnlyList<StockMovement>> GetMovementsByStockItemIdAsync(Guid stockItemId, CancellationToken ct = default)
        => await _context.StockMovements
            .Where(e => e.StockItemId == stockItemId)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(ct);

    public async Task<StockMovement> AddStockMovementAsync(StockMovement entity, CancellationToken ct = default)
    {
        await _context.StockMovements.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    // StockCategory
    public async Task<IReadOnlyList<StockCategory>> GetAllCategoriesAsync(CancellationToken ct = default)
        => await _context.StockCategories.ToListAsync(ct);

    public async Task<StockCategory?> GetCategoryByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.StockCategories.FindAsync(new object[] { id }, ct);
}
