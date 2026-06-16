using DentalManager.Application.Common.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Infrastructure.Repositories;

public class PurchaseRepository
{
    private readonly ApplicationDbContext _context;

    public PurchaseRepository(ApplicationDbContext context) => _context = context;

    // Supplier
    public async Task<Supplier?> GetSupplierByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Suppliers.FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Supplier>> GetAllSuppliersAsync(CancellationToken ct = default)
        => await _context.Suppliers.ToListAsync(ct);

    public async Task<Supplier> AddSupplierAsync(Supplier entity, CancellationToken ct = default)
    {
        await _context.Suppliers.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateSupplierAsync(Supplier entity, CancellationToken ct = default)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync(ct);
    }

    // PurchaseOrder
    public async Task<PurchaseOrder?> GetPurchaseOrderByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.PurchaseOrders.FindAsync(new object[] { id }, ct);

    public async Task<PurchaseOrder?> GetPurchaseOrderWithLinesAsync(Guid id, CancellationToken ct = default)
        => await _context.PurchaseOrders
            .Include(e => e.Lines)
            .ThenInclude(l => l.StockItem)
            .Include(e => e.Supplier)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<IReadOnlyList<PurchaseOrder>> GetPurchaseOrdersBySupplierAsync(Guid supplierId, CancellationToken ct = default)
        => await _context.PurchaseOrders
            .Where(e => e.SupplierId == supplierId)
            .OrderByDescending(e => e.Date)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<PurchaseOrder>> GetPurchaseOrdersByStatusAsync(Domain.Enums.PurchaseOrderStatus status, CancellationToken ct = default)
        => await _context.PurchaseOrders
            .Where(e => e.Status == status)
            .OrderByDescending(e => e.Date)
            .ToListAsync(ct);

    public async Task<PurchaseOrder> AddPurchaseOrderAsync(PurchaseOrder entity, CancellationToken ct = default)
    {
        await _context.PurchaseOrders.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdatePurchaseOrderAsync(PurchaseOrder entity, CancellationToken ct = default)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync(ct);
    }

    // PurchaseReceipt
    public async Task<PurchaseReceipt?> GetPurchaseReceiptByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.PurchaseReceipts.FindAsync(new object[] { id }, ct);

    public async Task<PurchaseReceipt?> GetPurchaseReceiptWithLinesAsync(Guid id, CancellationToken ct = default)
        => await _context.PurchaseReceipts
            .Include(e => e.Lines)
            .ThenInclude(l => l.StockItem)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<PurchaseReceipt> AddPurchaseReceiptAsync(PurchaseReceipt entity, CancellationToken ct = default)
    {
        await _context.PurchaseReceipts.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdatePurchaseReceiptAsync(PurchaseReceipt entity, CancellationToken ct = default)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync(ct);
    }
}
