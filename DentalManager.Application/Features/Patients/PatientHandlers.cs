using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Domain.Entities;
using DentalManager.Domain.Enums;
using FluentValidation;
using Mapster;
using MapsterMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DentalManager.Application.Features.Patients;

// COMMAND: Create
public record CreatePatientCommand(
    string FirstName,
    string LastName,
    DateTime DateOfBirth,
    Gender Gender,
    string? Phone,
    string? Email,
    string? Address,
    string? EmergencyContact,
    string? EmergencyPhone,
    string? InsuranceNumber,
    string? Notes
) : IRequest<Result<Guid>>;

public class CreatePatientCommandValidator : AbstractValidator<CreatePatientCommand>
{
    public CreatePatientCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Prénom est requis")
            .MaximumLength(100).WithMessage("Prénom ne peut pas dépasser 100 caractères");
        
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Nom est requis")
            .MaximumLength(100).WithMessage("Nom ne peut pas dépasser 100 caractères");
        
        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date de naissance est requise")
            .LessThan(DateTime.Today).WithMessage("Date de naissance doit être dans le passé");
        
        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Email invalide")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
        
        RuleFor(x => x.Phone)
            .Matches(@"^[\d\s\-\+\(\)]+$").WithMessage("Numéro de téléphone invalide")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));
    }
}

public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CreatePatientCommandHandler> _logger;
    
    public CreatePatientCommandHandler(
        IApplicationDbContext context,
        IMapper mapper,
        ILogger<CreatePatientCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }
    
    public async Task<Result<Guid>> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating patient: {FirstName} {LastName}", request.FirstName, request.LastName);
        
        // Check for duplicate email
        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var existing = await _context.Patients
                .AnyAsync(p => p.Email == request.Email.ToLowerInvariant() && !p.IsDeleted, cancellationToken);
            
            if (existing)
            {
                _logger.LogWarning("Patient with email {Email} already exists", request.Email);
                return Result<Guid>.Failure("Un patient avec cet email existe déjà");
            }
        }
        
        // Create entity using factory
        var patient = Patient.Create(
            request.FirstName,
            request.LastName,
            request.DateOfBirth,
            request.Gender,
            request.Phone,
            request.Email,
            request.Address,
            request.Notes
        );
        
        patient.UpdateContactInfo(request.Phone, request.Email, request.Address, request.EmergencyContact, request.EmergencyPhone);
        patient.UpdateInsurance(request.InsuranceNumber);
        
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Patient created successfully with ID: {PatientId}", patient.Id);
        
        return Result<Guid>.Success(patient.Id);
    }
}

// COMMAND: Update
public record UpdatePatientCommand(
    Guid Id,
    string FirstName,
    string LastName,
    DateTime DateOfBirth,
    Gender Gender,
    string? Phone,
    string? Email,
    string? Address,
    string? EmergencyContact,
    string? EmergencyPhone,
    string? InsuranceNumber,
    string? Notes
) : IRequest<Result<Guid>>;

public class UpdatePatientCommandValidator : AbstractValidator<UpdatePatientCommand>
{
    public UpdatePatientCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID patient est requis");
        
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Prénom est requis")
            .MaximumLength(100);
        
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Nom est requis")
            .MaximumLength(100);
        
        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Email invalide")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}

public class UpdatePatientCommandHandler : IRequestHandler<UpdatePatientCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<UpdatePatientCommandHandler> _logger;
    
    public UpdatePatientCommandHandler(IApplicationDbContext context, ILogger<UpdatePatientCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }
    
    public async Task<Result<Guid>> Handle(UpdatePatientCommand request, CancellationToken cancellationToken)
    {
        var patient = await _context.Patients.FindAsync(new object[] { request.Id }, cancellationToken);
        
        if (patient == null)
            return Result<Guid>.Failure("Patient non trouvé");
        
        if (patient.IsDeleted)
            return Result<Guid>.Failure("Patient a été supprimé");
        
        patient.UpdatePersonalInfo(request.FirstName, request.LastName, request.DateOfBirth, request.Gender);
        patient.UpdateContactInfo(request.Phone, request.Email, request.Address, request.EmergencyContact, request.EmergencyPhone);
        patient.UpdateInsurance(request.InsuranceNumber);
        patient.UpdateNotes(request.Notes);
        
        await _context.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Patient {PatientId} updated successfully", patient.Id);
        
        return Result<Guid>.Success(patient.Id);
    }
}

// COMMAND: Delete (Soft Delete)
public record DeletePatientCommand(Guid Id, string Reason) : IRequest<Result<bool>>;

public class DeletePatientCommandHandler : IRequestHandler<DeletePatientCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<DeletePatientCommandHandler> _logger;
    
    public DeletePatientCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        ILogger<DeletePatientCommandHandler> logger)
    {
        _context = context;
        _currentUser = currentUser;
        _logger = logger;
    }
    
    public async Task<Result<bool>> Handle(DeletePatientCommand request, CancellationToken cancellationToken)
    {
        var patient = await _context.Patients.FindAsync(new object[] { request.Id }, cancellationToken);
        
        if (patient == null)
            return Result<bool>.Failure("Patient non trouvé");
        
        if (patient.IsDeleted)
            return Result<bool>.Failure("Patient déjà supprimé");
        
        patient.SoftDelete(_currentUser.UserId.ToString());
        await _context.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Patient {PatientId} soft deleted by {UserId}", patient.Id, _currentUser.UserId);
        
        return Result<bool>.Success(true);
    }
}

// QUERY: Get By ID
public record GetPatientByIdQuery(Guid Id) : IRequest<Result<PatientDetailDto>>;

public record PatientDetailDto
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = null!;
    public string LastName { get; init; } = null!;
    public DateTime DateOfBirth { get; init; }
    public Gender Gender { get; init; }
    public string? Phone { get; init; }
    public string? Email { get; init; }
    public string? Address { get; init; }
    public string? EmergencyContact { get; init; }
    public string? EmergencyPhone { get; init; }
    public string? InsuranceNumber { get; init; }
    public string? Notes { get; init; }
    public int Age { get; init; }
    public string FullName { get; init; } = null!;
    public DateTime? LastVisitDate { get; init; }
    public int TotalAppointments { get; init; }
    public decimal TotalOutstanding { get; init; }
    public DateTime CreatedAt { get; init; }
}

public class GetPatientByIdQueryHandler : IRequestHandler<GetPatientByIdQuery, Result<PatientDetailDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    
    public GetPatientByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<Result<PatientDetailDto>> Handle(GetPatientByIdQuery request, CancellationToken cancellationToken)
    {
        var patient = await _context.Patients
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Id && !p.IsDeleted, cancellationToken);
        
        if (patient == null)
            return Result<PatientDetailDto>.Failure("Patient non trouvé");
        
        // Get additional stats
        var totalAppointments = await _context.Appointments
            .CountAsync(a => a.PatientId == patient.Id, cancellationToken);
        
        var totalOutstanding = await _context.Invoices
            .Where(i => i.PatientId == patient.Id && (i.Status == InvoiceStatus.Validated || i.Status == InvoiceStatus.PartiallyPaid || i.Status == InvoiceStatus.Overdue))
            .SumAsync(i => i.BalanceDue, cancellationToken);
        
        var dto = new PatientDetailDto
        {
            Id = patient.Id,
            FirstName = patient.FirstName,
            LastName = patient.LastName,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender,
            Phone = patient.Phone,
            Email = patient.Email,
            Address = patient.Address,
            EmergencyContact = patient.EmergencyContact,
            EmergencyPhone = patient.EmergencyPhone,
            InsuranceNumber = patient.InsuranceNumber,
            Notes = patient.Notes,
            Age = patient.Age,
            FullName = patient.FullName,
            LastVisitDate = patient.LastVisitDate,
            TotalAppointments = totalAppointments,
            TotalOutstanding = totalOutstanding,
            CreatedAt = patient.CreatedAt
        };
        
        return Result<PatientDetailDto>.Success(dto);
    }
}

// QUERY: Get With Pagination
public record GetPatientsWithPaginationQuery(
    string? SearchTerm = null,
    Gender? Gender = null,
    int Page = 1,
    int PageSize = 10,
    string OrderBy = "LastName",
    bool Ascending = true
) : IRequest<PagedResult<PatientListDto>>;

public record PatientListDto
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = null!;
    public string LastName { get; init; } = null!;
    public DateTime DateOfBirth { get; init; }
    public Gender Gender { get; init; }
    public string? Phone { get; init; }
    public string? Email { get; init; }
    public int Age { get; init; }
    public string FullName { get; init; } = null!;
    public DateTime? LastVisitDate { get; init; }
    public DateTime CreatedAt { get; init; }
}

public class GetPatientsWithPaginationQueryHandler 
    : IRequestHandler<GetPatientsWithPaginationQuery, PagedResult<PatientListDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    
    public GetPatientsWithPaginationQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<PagedResult<PatientListDto>> Handle(
        GetPatientsWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.Patients
            .AsNoTracking()
            .Where(p => !p.IsDeleted);
        
        // Apply filters
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var search = request.SearchTerm.ToLower();
            query = query.Where(p =>
                p.FirstName.ToLower().Contains(search) ||
                p.LastName.ToLower().Contains(search) ||
                (p.Email != null && p.Email.ToLower().Contains(search)) ||
                (p.Phone != null && p.Phone.Contains(search)));
        }
        
        if (request.Gender.HasValue)
            query = query.Where(p => p.Gender == request.Gender);
        
        // Get total count
        var totalCount = await query.CountAsync(cancellationToken);
        
        // Apply sorting
        query = request.OrderBy.ToLower() switch
        {
            "firstname" => request.Ascending ? query.OrderBy(p => p.FirstName) : query.OrderByDescending(p => p.FirstName),
            "dateofbirth" => request.Ascending ? query.OrderBy(p => p.DateOfBirth) : query.OrderByDescending(p => p.DateOfBirth),
            "createdat" => request.Ascending ? query.OrderBy(p => p.CreatedAt) : query.OrderByDescending(p => p.CreatedAt),
            "lastvisitdate" => request.Ascending ? query.OrderBy(p => p.LastVisitDate) : query.OrderByDescending(p => p.LastVisitDate),
            _ => request.Ascending ? query.OrderBy(p => p.LastName).ThenBy(p => p.FirstName) : query.OrderByDescending(p => p.LastName).ThenByDescending(p => p.FirstName)
        };
        
        // Apply pagination
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new PatientListDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                DateOfBirth = p.DateOfBirth,
                Gender = p.Gender,
                Phone = p.Phone,
                Email = p.Email,
                Age = DateTime.Today.Year - p.DateOfBirth.Year - (p.DateOfBirth.Date > DateTime.Today.AddYears(-(DateTime.Today.Year - p.DateOfBirth.Year)) ? 1 : 0),
                FullName = p.FirstName + " " + p.LastName,
                LastVisitDate = p.LastVisitDate,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync(cancellationToken);
        
        return new PagedResult<PatientListDto>(items, totalCount, request.Page, request.PageSize);
    }
}

// Mapping Profile
public class PatientMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Patient, PatientDetailDto>();
        config.NewConfig<Patient, PatientListDto>();
    }
}