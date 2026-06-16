using DentalManager.Application.Common.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Domain.Interfaces;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly ApplicationDbContext _context;

    public AppointmentRepository(ApplicationDbContext context) => _context = context;

    public async Task<Appointment?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Appointments.FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Appointment>> GetAllAsync(CancellationToken ct = default)
        => await _context.Appointments.ToListAsync(ct);

    public async Task<Appointment> AddAsync(Appointment entity, CancellationToken ct = default)
    {
        await _context.Appointments.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAsync(Appointment entity, CancellationToken ct = default)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Appointment entity, CancellationToken ct = default)
    {
        _context.Appointments.Remove(entity);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<int> CountAsync(CancellationToken ct = default)
        => await _context.Appointments.CountAsync(ct);

    public async Task<IReadOnlyList<Appointment>> GetByPatientIdAsync(Guid patientId, CancellationToken ct = default)
        => await _context.Appointments
            .Where(e => e.PatientId == patientId)
            .OrderByDescending(e => e.ScheduledDateTime)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Appointment>> GetByDateRangeAsync(DateTime start, DateTime end, CancellationToken ct = default)
        => await _context.Appointments
            .Where(e => e.ScheduledDateTime >= start && e.ScheduledDateTime <= end)
            .OrderBy(e => e.ScheduledDateTime)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Appointment>> GetByDateAsync(DateTime date, CancellationToken ct = default)
    {
        var start = date.Date;
        var end = start.AddDays(1);
        return await GetByDateRangeAsync(start, end, ct);
    }

    public async Task<bool> HasConflictAsync(DateTime start, DateTime end, Guid? excludeId = null, CancellationToken ct = default)
    {
        var query = _context.Appointments
            .Where(e => e.Status != Domain.Enums.AppointmentStatus.Cancelled &&
                        e.ScheduledDateTime < end && e.EndDateTime > start);

        if (excludeId.HasValue)
            query = query.Where(e => e.Id != excludeId.Value);

        return await query.AnyAsync(ct);
    }
}
