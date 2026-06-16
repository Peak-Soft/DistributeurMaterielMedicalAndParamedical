using DentalManager.Application.Common.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Domain.Interfaces;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Infrastructure.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly ApplicationDbContext _context;

    public InvoiceRepository(ApplicationDbContext context) => _context = context;

    public async Task<Invoice?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Invoices.FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Invoice>> GetAllAsync(CancellationToken ct = default)
        => await _context.Invoices.ToListAsync(ct);

    public async Task<Invoice> AddAsync(Invoice entity, CancellationToken ct = default)
    {
        await _context.Invoices.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAsync(Invoice entity, CancellationToken ct = default)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Invoice entity, CancellationToken ct = default)
    {
        _context.Invoices.Remove(entity);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<int> CountAsync(CancellationToken ct = default)
        => await _context.Invoices.CountAsync(ct);

    public async Task<Invoice?> GetByIdWithLinesAsync(Guid id, CancellationToken ct = default)
        => await _context.Invoices
            .Include(e => e.Lines)
            .ThenInclude(l => l.StockItem)
            .Include(e => e.Lines)
            .ThenInclude(l => l.Act)
            .Include(e => e.Patient)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<IReadOnlyList<Invoice>> GetByPatientIdAsync(Guid patientId, CancellationToken ct = default)
        => await _context.Invoices
            .Where(e => e.PatientId == patientId)
            .OrderByDescending(e => e.Date)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Invoice>> GetByStatusAsync(Domain.Enums.InvoiceStatus status, CancellationToken ct = default)
        => await _context.Invoices
            .Where(e => e.Status == status)
            .OrderByDescending(e => e.Date)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Invoice>> GetOverdueInvoicesAsync(CancellationToken ct = default)
        => await _context.Invoices
            .Where(e => e.Status != Domain.Enums.InvoiceStatus.Paid &&
                        e.Status != Domain.Enums.InvoiceStatus.Cancelled &&
                        e.DueDate < DateTime.UtcNow)
            .OrderBy(e => e.DueDate)
            .ToListAsync(ct);
}
