using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Infrastructure.Repositories;

public class TreasuryRepository
{
    private readonly ApplicationDbContext _context;

    public TreasuryRepository(ApplicationDbContext context) => _context = context;

    // CashMovement
    public async Task<CashMovement?> GetCashMovementByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.CashMovements.FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<CashMovement>> GetCashMovementsByDateRangeAsync(DateTime start, DateTime end, CancellationToken ct = default)
        => await _context.CashMovements
            .Where(e => e.Date >= start && e.Date <= end)
            .OrderByDescending(e => e.Date)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<CashMovement>> GetUnreconciledMovementsAsync(CancellationToken ct = default)
        => await _context.CashMovements
            .Where(e => !e.IsReconciled)
            .OrderByDescending(e => e.Date)
            .ToListAsync(ct);

    public async Task<CashMovement> AddCashMovementAsync(CashMovement entity, CancellationToken ct = default)
    {
        await _context.CashMovements.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateCashMovementAsync(CashMovement entity, CancellationToken ct = default)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync(ct);
    }

    // ExpenseCategory
    public async Task<IReadOnlyList<ExpenseCategory>> GetAllExpenseCategoriesAsync(CancellationToken ct = default)
        => await _context.ExpenseCategories.ToListAsync(ct);

    public async Task<ExpenseCategory?> GetExpenseCategoryByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.ExpenseCategories.FindAsync(new object[] { id }, ct);

    // BankAccount
    public async Task<BankAccount?> GetBankAccountByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.BankAccounts.FindAsync(new object[] { id }, ct);

    public async Task<BankAccount?> GetDefaultBankAccountAsync(CancellationToken ct = default)
        => await _context.BankAccounts.FirstOrDefaultAsync(e => e.IsDefault, ct);

    public async Task<IReadOnlyList<BankAccount>> GetAllBankAccountsAsync(CancellationToken ct = default)
        => await _context.BankAccounts.ToListAsync(ct);

    public async Task UpdateBankAccountAsync(BankAccount entity, CancellationToken ct = default)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync(ct);
    }

    // BankStatementLine
    public async Task<IReadOnlyList<BankStatementLine>> GetUnreconciledBankLinesAsync(Guid bankAccountId, CancellationToken ct = default)
        => await _context.BankStatementLines
            .Where(e => e.BankAccountId == bankAccountId && !e.IsReconciled)
            .OrderBy(e => e.Date)
            .ToListAsync(ct);

    public async Task UpdateBankStatementLineAsync(BankStatementLine entity, CancellationToken ct = default)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync(ct);
    }

    public async Task AddBankStatementLineAsync(BankStatementLine entity, CancellationToken ct = default)
    {
        await _context.BankStatementLines.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
    }
}
