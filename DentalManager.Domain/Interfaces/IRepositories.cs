namespace DentalManager.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}

public interface IReadRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}

public interface IPatientRepository : IRepository<Entities.Patient>
{
    Task<Entities.Patient?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Entities.Patient?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Entities.Patient>> SearchAsync(string searchTerm, int skip, int take, CancellationToken cancellationToken = default);
    Task<int> SearchCountAsync(string searchTerm, CancellationToken cancellationToken = default);
}

public interface IAppointmentRepository : IRepository<Entities.Appointment>
{
    Task<IReadOnlyList<Entities.Appointment>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Entities.Appointment>> GetByDateRangeAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Entities.Appointment>> GetByDateAsync(DateTime date, CancellationToken cancellationToken = default);
    Task<bool> HasConflictAsync(DateTime start, DateTime end, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

public interface IInvoiceRepository : IRepository<Entities.Invoice>
{
    Task<Entities.Invoice?> GetByIdWithLinesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Entities.Invoice>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Entities.Invoice>> GetByStatusAsync(Enums.InvoiceStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Entities.Invoice>> GetOverdueInvoicesAsync(CancellationToken cancellationToken = default);
}