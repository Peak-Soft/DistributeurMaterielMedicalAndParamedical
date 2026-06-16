using DentalManager.Domain.Entities;
using DentalManager.Domain.Interfaces;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Infrastructure.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly ApplicationDbContext _context;
    
    public PatientRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<Patient?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Patients.FindAsync(new object[] { id }, cancellationToken);
    }
    
    public async Task<IReadOnlyList<Patient>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Patients.ToListAsync(cancellationToken);
    }
    
    public async Task<Patient> AddAsync(Patient entity, CancellationToken cancellationToken = default)
    {
        await _context.Patients.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }
    
    public async Task UpdateAsync(Patient entity, CancellationToken cancellationToken = default)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync(cancellationToken);
    }
    
    public async Task DeleteAsync(Patient entity, CancellationToken cancellationToken = default)
    {
        _context.Patients.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }
    
    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Patients.CountAsync(cancellationToken);
    }
    
    public async Task<Patient?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _context.Patients
            .FirstOrDefaultAsync(p => p.Email == email.ToLowerInvariant(), cancellationToken);
    }
    
    public async Task<Patient?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Patients
            .Include(p => p.Appointments)
            .Include(p => p.Invoices)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
    
    public async Task<IReadOnlyList<Patient>> SearchAsync(string searchTerm, int skip, int take, CancellationToken cancellationToken = default)
    {
        var search = searchTerm.ToLower();
        return await _context.Patients
            .Where(p => !p.IsDeleted &&
                (p.FirstName.ToLower().Contains(search) ||
                 p.LastName.ToLower().Contains(search) ||
                 (p.Email != null && p.Email.ToLower().Contains(search))))
            .OrderBy(p => p.LastName)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }
    
    public async Task<int> SearchCountAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        var search = searchTerm.ToLower();
        return await _context.Patients
            .Where(p => !p.IsDeleted &&
                (p.FirstName.ToLower().Contains(search) ||
                 p.LastName.ToLower().Contains(search) ||
                 (p.Email != null && p.Email.ToLower().Contains(search))))
            .CountAsync(cancellationToken);
    }
}