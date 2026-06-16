# 🦷 DentalManager - Architecture Application de Gestion de Cabinet Dentaire

> **Version:** 1.0.0 | **.NET 8** | **Clean Architecture + CQRS**

---

## 📋 Table des Matières

1. [Vue d'Ensemble de l'Architecture](#1-vue-densemble-de-larchitecture)
2. [Structure de Solution](#2-structure-de-solution)
3. [Responsabilités de Chaque Couche](#3-responsabilités-de-chaque-couche)
4. [Modules Métiers](#4-modules-métiers)
5. [Flux CQRS de Bout en Bout](#5-flux-cqrs-de-bout-en-bout)
6. [Convention de Nommage](#6-convention-de-nommage)
7. [Technologies et Dépendances](#7-technologies-et-dépendances)
8. [Support Multi-Tenant](#8-support-multi-tenant)
9. [Features Transversales](#9-features-transversales)

---

## 1. Vue d'Ensemble de l'Architecture

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                              WEB UI (Blazor)                                 │
│   ┌─────────┐ ┌─────────┐ ┌─────────┐ ┌─────────┐ ┌─────────┐             │
│   │ Patients│ │  Rende- │ │ Facture │ │  Stock  │ │  Admin  │             │
│   │  Page   │ │  vous   │ │  ation  │ │         │ │  Panel  │             │
│   └────┬────┘ └────┬────┘ └────┬────┘ └────┬────┘ └────┬────┘             │
└────────┼───────────┼───────────┼───────────┼───────────┼───────────────────┘
         │           │           │           │           │
         ▼           ▼           ▼           ▼           ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                         APPLICATION LAYER (CQRS)                             │
│   ┌─────────────────────────────────────────────────────────────────────┐   │
│   │                         MEDIATR HANDLERS                              │   │
│   │  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐             │   │
│   │  │Commands  │  │ Queries  │  │ Validators│ │Behaviors │             │   │
│   │  │(Write)   │  │ (Read)   │  │          │ │(Logging, │             │   │
│   │  │          │  │          │  │          │ │ Tx, Perf)│             │   │
│   │  └────┬─────┘  └────┬─────┘  └──────────┘  └──────────┘             │   │
│   └───────┼─────────────┼────────────────────────────────────────────────┘   │
└───────────┼─────────────┼────────────────────────────────────────────────────┘
            │             │
            ▼             ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                              DOMAIN LAYER                                    │
│   ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐     │
│   │ Entities │  │  Value   │  │  Enums   │  │  Events  │  │Exceptions│     │
│   │ (Agg re- │  │ Objects  │  │          │  │(Domain & │  │          │     │
│   │  gates)  │  │          │  │          │  │ App)     │  │          │     │
│   └──────────┘  └──────────┘  └──────────┘  └──────────┘  └──────────┘     │
└─────────────────────────────────────────────────────────────────────────────┘
                                     │
                                     ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                          INFRASTRUCTURE LAYER                                │
│   ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐     │
│   │ EF Core │  │Repositories│ │Identity  │  │ Services │  │ Logging  │     │
│   │ DbContext│ │Impl       │  │(Auth,JWT)│  │(Email,PDF)│  │(Serilog) │     │
│   └──────────┘  └──────────┘  └──────────┘  └──────────┘  └──────────┘     │
└─────────────────────────────────────────────────────────────────────────────┘
                                     │
                                     ▼
                              ┌──────────────┐
                              │  PostgreSQL  │
                              │   Database   │
                              └──────────────┘
```

---

## 2. Structure de Solution

```
DentalManager/
│
├── DentalManager.Domain/                     # ⭐ Couche Core - Aucune dépendance
│   ├── Entities/                             # Agrégats racine (Patient, Appointment, etc.)
│   ├── ValueObjects/                        # objets de valeur (Money, Address, PhoneNumber)
│   ├── Enums/                               # Énumérations (Gender, AppointmentStatus, etc.)
│   ├── Interfaces/                          # Contracts (IRepository, IDomainEvent)
│   ├── Events/                              # Événements domaine (PatientCreated, etc.)
│   └── Exceptions/                          # Exceptions métier custom
│
├── DentalManager.Application/               # ⭐ Use Cases - Dépend du Domain uniquement
│   ├── Features/                            # Organisé par module métier
│   │   ├── Patients/
│   │   │   ├── Commands/
│   │   │   │   ├── CreatePatient/
│   │   │   │   │   ├── CreatePatientCommand.cs
│   │   │   │   │   └── CreatePatientCommandHandler.cs
│   │   │   │   │   ├── UpdatePatient/
│   │   │   │   │   └── DeletePatient/
│   │   │   │   └── Queries/
│   │   │   │       ├── GetPatientById/
│   │   │   │       ├── GetPatientsList/
│   │   │   │       └── GetPatientsWithPagination/
│   │   │   │
│   │   │   ├── Appointments/
│   │   │   ├── Invoices/
│   │   │   ├── Consultations/
│   │   │   ├── Acts/
│   │   │   ├── Stock/
│   │   │   ├── Purchases/
│   │   │   ├── Treasury/
│   │   │   └── Users/
│   │
│   └── Common/
│       ├── Interfaces/                      # ICurrentUser, IDateTime, etc.
│       ├── Models/                          # PagedResult, Result, etc.
│       ├── Mappings/                        # Mapster mappings
│       └── Behaviors/                       # Pipeline behaviors (Validation, Logging, Tx)
│
├── DentalManager.Infrastructure/            # ⭐ Implémentations - Accès données, ext services
│   ├── Data/
│   │   ├── ApplicationDbContext.cs
│   │   ├── Configurations/                  # EF Core Entity Configurations
│   │   └── Migrations/
│   ├── Repositories/                        # Implémentation des repositories
│   ├── Services/                            # Services externes (Email, PDF, etc.)
│   ├── Identity/                           # ASP.NET Identity, JWT
│   └── Logging/                             # Config Serilog
│
├── DentalManager.WebUI/                    # ⭐ Présentation (Blazor Server/WASM)
│   ├── Areas/
│   │   └── Admin/                          # Zone admin
│   ├── Pages/                              # Razor Pages
│   │   ├── Patients/
│   │   ├── Appointments/
│   │   ├── Invoices/
│   │   ├── Stock/
│   │   ├── Reports/
│   │   └── _Host.cshtml
│   ├── Components/                         # Blazor components réutilisables
│   │   ├── Layout/
│   │   ├── Forms/
│   │   ├── Tables/
│   │   └── Modals/
│   ├── Shared/
│   │   ├── MainLayout.razor
│   │   ├── NavMenu.razor
│   │   └── SharedComponent.razor
│   ├── Services/                           # Services Blazor (API client, etc.)
│   ├── Validators/                         # FluentValidation (optionnel, peut être en Application)
│   ├── _Imports.razor
│   ├── App.razor
│   └── Program.cs
│
└── DentalManager.Common/                    # ⭐ Kernel partagé
    ├── Extensions/                          # Extension methods
    ├── Middleware/                          # Middleware custom
    └── Constants/                          # Constantes partagées
├── tests/
│   ├── DentalManager.Domain.UnitTests/
│   ├── DentalManager.Application.UnitTests/
│   ├── DentalManager.Infrastructure.IntegrationTests/
│   └── DentalManager.WebUI.E2ETests/
│
├── docs/
│   ├── architecture.md                         # Ce document
│   ├── cqrs-flow.md                            # Diagrammes flux CQRS
│   └── naming-conventions.md                   # Conventions de nommage
│
├── scripts/
│   ├── init-database.sql
│   └── seed-data.sql
│
├── DentalManager.sln
└── README.md
```

---

## 3. Responsabilités de Chaque Couche

### 3.1 Domain Layer (DentalManager.Domain)

**Principe :** Aucune dépendance externe. 100% business logic pur.

```
✅ RESPONSABILITÉS :
├── Définir les entités métier (Patient, Appointment, Invoice, etc.)
├── Implémenter les règles de domaine / invariants
├── Définir les objets de valeur (Value Objects)
├── Déclarer les interfaces des repositories (contrats)
├── Publier des événements de domaine
├── Gérer les exceptions métier
└── Aucune connaissance de EF Core, ASP.NET, etc.
```

**Règles :**
- Pas de `using Microsoft.EntityFrameworkCore`
- Pas de références à `System.Web` ou `HttpContext`
- Les entités implémentent `IAggregateRoot` si applicable
- Soft delete via interface `ISoftDeletable`

**Exemple - Entité Patient :**

```csharp
namespace DentalManager.Domain.Entities;

public class Patient : BaseEntity, IAggregateRoot
{
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public DateTime DateOfBirth { get; private set; }
    public Gender Gender { get; private set; }
    public string? Phone { get; private set; }
    public string? Email { get; private set; }
    public string? Address { get; private set; }
    public string? Notes { get; private set; }
    
    // Navigation properties
    private readonly List<Appointment> _appointments = new();
    public IReadOnlyCollection<Appointment> Appointments => _appointments.AsReadOnly();
    
    private readonly List<Invoice> _invoices = new();
    public IReadOnlyCollection<Invoice> Invoices => _invoices.AsReadOnly();
    
    // Domain Methods
    public void UpdateContactInfo(string? phone, string? email, string? address)
    {
        Phone = phone;
        Email = email;
        Address = address;
        AddDomainEvent(new PatientContactInfoUpdatedEvent(this));
    }
    
    public static Patient Create(string firstName, string lastName, DateTime dob, Gender gender)
    {
        // Domain validation
        if (string.IsNullOrWhiteSpace(firstName))
            throw new DomainException("FirstName is required");
            
        return new Patient
        {
            FirstName = firstName,
            LastName = lastName,
            DateOfBirth = dob,
            Gender = gender
        };
    }
}
```

### 3.2 Application Layer (DentalManager.Application)

**Principe :** Orchestre les cas d'utilisation. Dépend uniquement du Domain.

```
✅ RESPONSABILITÉS :
├── Implémenter les handlers CQRS (Commands & Queries)
├── Définir les DTOs (Data Transfer Objects)
├── Valider les commandes (FluentValidation)
├── Gérer la mapping (Mapster/AutoMapper)
├── Appliquer les behaviors pipeline (Logging, Tx, Validation)
├── Dépendre du Domain ONLY
└── Aucune connaissance de la base de données ou du HTTP
```

**Structure CQRS :**

```
Features/
├── Module/
│   ├── Commands/
│   │   ├── CreateXxx/
│   │   │   ├── CreateXxxCommand.cs          # Input
│   │   │   ├── CreateXxxCommandValidator.cs # Validation
│   │   │   └── CreateXxxCommandHandler.cs   # Logic
│   │   ├── UpdateXxx/
│   │   └── DeleteXxx/
│   │
│   └── Queries/
│       ├── GetXxxById/
│       │   ├── GetXxxByIdQuery.cs
│       │   └── GetXxxByIdQueryHandler.cs
│       ├── GetXxxList/
│       └── GetXxxWithPagination/
│
├── DTOs/
│   ├── PatientDto.cs
│   └── PatientListDto.cs
│
└── Mappings/
    └── MappingProfile.cs
```

**Exemple - Command Handler :**

```csharp
namespace DentalManager.Application.Features.Patients.Commands.CreatePatient;

public record CreatePatientCommand(
    string FirstName,
    string LastName,
    DateTime DateOfBirth,
    Gender Gender,
    string? Phone,
    string? Email,
    string? Address,
    string? Notes
) : IRequest<Result<int>>;

public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    
    public CreatePatientCommandHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<Result<int>> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
    {
        // 1. Business validation (domain-level)
        var existingPatient = await _context.Patients
            .AnyAsync(p => p.Email == request.Email && !p.IsDeleted, cancellationToken);
            
        if (existingPatient)
            return Result<int>.Failure("Un patient avec cet email existe déjà.");
        
        // 2. Create entity
        var patient = Patient.Create(
            request.FirstName,
            request.LastName,
            request.DateOfBirth,
            request.Gender
        );
        
        patient.UpdateContactInfo(request.Phone, request.Email, request.Address);
        
        // 3. Persist
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync(cancellationToken);
        
        // 4. Return
        return Result<int>.Success(patient.Id);
    }
}
```

**Behaviors Pipeline (Middleware CQRS) :**

```csharp
// Validation Behavior
public class ValidationBehavior<TRequest, TResponse> 
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;
    
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            
            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();
            
            if (failures.Count != 0)
                throw new ValidationException(failures);
        }
        
        return await next();
    }
}
```

### 3.3 Infrastructure Layer (DentalManager.Infrastructure)

**Principe :** Implémente les abstractions du Domain et Application.

```
✅ RESPONSABILITÉS :
├── Implémenter IApplicationDbContext (EF Core)
├── Implémenter les repositories
├── Configurer ASP.NET Identity / JWT
├── Implémenter les services externes (Email, PDF, etc.)
├── Configurer Serilog / Logging
├── Aucune règle métier
└── Dépend du Domain et Application
```

**DbContext Example :**

```csharp
public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Act> Acts => Set<Act>();
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<User> Users => Set<User>();
    
    // Multi-tenant support
    public Guid? TenantId { get; set; }
    
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Apply audit fields
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedBy = _currentUserService.UserId;
                    entry.Entity.CreatedAt = _dateTimeService.Now;
                    break;
                case EntityState.Modified:
                    entry.Entity.ModifiedBy = _currentUserService.UserId;
                    entry.Entity.ModifiedAt = _dateTimeService.Now;
                    break;
            }
        }
        
        return await base.SaveChangesAsync(cancellationToken);
    }
}
```

### 3.4 WebUI Layer (DentalManager.WebUI)

**Principe :** Présentation. Dépend de l'Application.

```
✅ RESPONSABILITÉS :
├── Pages Blazor / Razor
├── Components réutilisables
├── Layouts et navigation
├── Authentification UI
├── Validation côté client
├── Consommer les handlers via MediatR ou API
└── Aucune logique métier
```

---

## 4. Modules Métiers

### 4.1 Module Patients

```
Entités     : Patient, PatientDocument
Commands    : CreatePatient, UpdatePatient, DeletePatient, ImportPatients
Queries     : GetPatientById, GetPatientsList, GetPatientAppointments, SearchPatients
ValueObjects: PatientSearchCriteria
```

### 4.2 Module Rendez-vous (Appointments)

```
Entités     : Appointment, AppointmentReminder
Commands    : CreateAppointment, UpdateAppointment, CancelAppointment, RescheduleAppointment
Queries     : GetAppointmentById, GetAppointmentsByDate, GetAppointmentsCalendar, GetAvailableSlots
Domain Events: AppointmentCreated, AppointmentReminderSent
```

### 4.3 Module Consultations & Actes

```
Entités     : Consultation, Act, ActCategory
Commands    : CreateConsultation, AddActToConsultation, CloseConsultation
Queries     : GetConsultationById, GetActsByCategory, GetPatientMedicalHistory
```

### 4.4 Module Facturation

```
Entités     : Invoice, InvoiceLine, Payment, PaymentMethod
Commands    : CreateInvoice, AddInvoiceLine, RecordPayment, CancelInvoice, ApplyDiscount
Queries     : GetInvoiceById, GetInvoicesByPatient, GetInvoicesByDateRange, GetUnpaidInvoices
Domain Events: InvoiceCreated, PaymentReceived, InvoiceOverdue
```

### 4.5 Module Stock Pharmacie

```
Entités     : StockItem, StockCategory, StockMovement, StockAlert
Commands    : AddStockItem, UpdateStock, RecordStockMovement, SetLowStockAlert, AdjustStock
Queries     : GetStockItems, GetLowStockItems, GetStockMovements, GetExpiringItems
```

### 4.6 Module Achats

```
Entités     : PurchaseOrder, PurchaseOrderLine, Supplier
Commands    : CreatePurchaseOrder, ApprovePurchase, ReceiveGoods
Queries     : GetPurchaseOrders, GetPendingOrders, GetSupplierOrders
```

### 4.7 Module Trésorerie

```
Entités     : CashMovement, BankAccount, Expense, Revenue
Commands    : RecordIncome, RecordExpense, TransferBetweenAccounts, ReconcileBankAccount
Queries     : GetCashFlow, GetDailyBalance, GetExpensesByPeriod, GetTreasuryDashboard
```

### 4.8 Module Utilisateurs & Auth

```
Entités     : User, Role, Permission, UserRole
Commands    : CreateUser, UpdateUser, AssignRole, ChangePassword
Queries     : GetUsers, GetUserById, GetRoles, GetUserPermissions
```

---

## 5. Flux CQRS de Bout en Bout

### 5.1 Flux d'une Commande (Write)

```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              CREATE PATIENT - FLOW                               │
└─────────────────────────────────────────────────────────────────────────────────┘

  1. User remplit le formulaire dans Blazor
                │
                ▼
  2. Blazor envoie CreatePatientCommand via MediatR
                │
                ▼
  ┌─────────────────────────────────────────────────────────────┐
  │                    PIPELINE BEHAVIORS                         │
  │  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐          │
  │  │  Logging    │→ │ Validation  │→ │   Tx        │          │
  │  │  Behavior   │  │  Behavior   │  │  Behavior   │          │
  │  └─────────────┘  └─────────────┘  └─────────────┘          │
  └─────────────────────────────────────────────────────────────┘
                │
                ▼
  3. CreatePatientCommandHandler.Handle() s'exécute
     ├── Valide existence doublon
     ├── Crée Patient entity
     ├── Appelle _context.Patients.Add(patient)
     ├── Appelle _context.SaveChangesAsync()
     └── Publish domain event (PatientCreated)
                │
                ▼
  4. Infrastructure/Repositories/PatientRepository
     └── EF Core insère dans PostgreSQL
                │
                ▼
  5. Réponse Result<int> (patient ID)
                │
                ▼
  6. Blazor affiche notification succès
```

### 5.2 Flux d'une Query (Read)

```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                         GET PATIENTS LIST - FLOW                                 │
└─────────────────────────────────────────────────────────────────────────────────┘

  1. User accède à /patients
                │
                ▼
  2. Blazor envoie GetPatientsWithPaginationQuery
                │
                ▼
  3. GetPatientsWithPaginationQueryHandler.Handle()
     ├── Construit IQueryable<Patient>
     ├── Applique filtres (search, gender, etc.)
     ├── Applique tri
     ├── Applique pagination (Skip/Take)
     ├── Project vers PatientListDto (Select)
     └── Retourne PagedResult<PatientListDto>
                │
                ▼
  4. NO SaveChanges (lecture seule)
                │
                ▼
  5. Blazor reçoit PagedResult
     ├── Affiche la grille
     └── Affiche la pagination
```

### 5.3 Code Example - Query avec Pagination

```csharp
// Query
public record GetPatientsWithPaginationQuery(
    string? SearchTerm,
    Gender? Gender,
    int Page = 1,
    int PageSize = 10,
    string OrderBy = "LastName",
    bool Ascending = true
) : IRequest<PagedResult<PatientListDto>>;

// Handler
public class GetPatientsWithPaginationQueryHandler 
    : IRequestHandler<GetPatientsWithPaginationQuery, PagedResult<PatientListDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    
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
                (p.Email != null && p.Email.ToLower().Contains(search)));
        }
        
        if (request.Gender.HasValue)
            query = query.Where(p => p.Gender == request.Gender);
        
        // Get total count
        var totalCount = await query.CountAsync(cancellationToken);
        
        // Apply sorting
        query = request.OrderBy.ToLower() switch
        {
            "firstname" => request.Ascending ? query.OrderBy(p => p.FirstName) : query.OrderByDescending(p => p.FirstName),
            "dob" => request.Ascending ? query.OrderBy(p => p.DateOfBirth) : query.OrderByDescending(p => p.DateOfBirth),
            _ => request.Ascending ? query.OrderBy(p => p.LastName) : query.OrderByDescending(p => p.LastName)
        };
        
        // Apply pagination
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ProjectTo<PatientListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
        
        return new PagedResult<PatientListDto>(items, totalCount, request.Page, request.PageSize);
    }
}
```

---

## 6. Convention de Nommage

### 6.1 Projet et Namespaces

| Couche | Namespace Pattern | Exemple |
|--------|-------------------|---------|
| Domain | `DentalManager.Domain.{SubFolder}` | `DentalManager.Domain.Entities` |
| Application | `DentalManager.Application.{Feature}.{Type}` | `DentalManager.Application.Features.Patients.Commands` |
| Infrastructure | `DentalManager.Infrastructure.{Category}` | `DentalManager.Infrastructure.Data` |
| WebUI | `DentalManager.WebUI.Pages.{Module}` | `DentalManager.WebUI.Pages.Patients` |

### 6.2 Fichiers

| Type | Convention | Exemple |
|------|------------|---------|
| Entity | `{EntityName}.cs` | `Patient.cs` |
| Command | `{Action}{Entity}Command.cs` | `CreatePatientCommand.cs` |
| Query | `{Action}{Entity}Query.cs` | `GetPatientByIdQuery.cs` |
| Handler | `{Command/Query}Handler.cs` | `CreatePatientCommandHandler.cs` |
| Validator | `{Command}Validator.cs` | `CreatePatientCommandValidator.cs` |
| DTO | `{Entity}{Purpose}Dto.cs` | `PatientListDto.cs`, `PatientDetailDto.cs` |
| Event | `{Entity}{Action}Event.cs` | `PatientCreatedEvent.cs` |
| Interface | `I{InterfaceName}.cs` | `IPatientRepository.cs` |
| Component | `{ComponentName}.razor` | `PatientForm.razor` |

### 6.3 Classes et Méthodes

```csharp
// ✅ CORRECT
public class Patient
{
    public string FirstName { get; private set; }
    public DateTime DateOfBirth { get; private set; }
    
    public void UpdateContactInfo(string? phone, string? email) { }
    public static Patient Create(string firstName, string lastName, DateTime dob) { }
}

// ❌ INCORRECT
public class patient
{
    public string first_name { get; set; }
    public void update_contact_info() { }
}
```

### 6.4 Variables et Propriétés

```csharp
// ✅ Variables locales : camelCase
var patientList = new List<Patient>();
var firstName = "John";

// ✅ Propriétés : PascalCase
public string FirstName { get; set; }
public int Age { get; }

// ✅ Champs privés : _camelCase
private readonly List<Appointment> _appointments = new();
```

### 6.5 Async Methods

```csharp
// ✅ Toujours suffixe Async
public async Task<Result<int>> Handle(CreatePatientCommand request, CancellationToken ct)
{
    var patient = await _repository.GetByIdAsync(request.Id, ct);
    await _context.SaveChangesAsync(ct);
}

// ❌ Pas de suffixe Async pour les handlers MediatR (convention MediatR)
// public async Task<Result<int>> HandleAsync(...) // Non
```

---

## 7. Technologies et Dépendances

### 7.1 Dependencies Overview

```
DentalManager.sln
│
├── src/
│   ├── DentalManager.Domain/
│   │   └── (Aucun package externe - Pure C#)
│   │
│   ├── DentalManager.Application/
│   │   ├── MediatR (12.x)
│   │   ├── FluentValidation (11.x)
│   │   ├── Mapster (7.x)
│   │   └── Microsoft.Extensions.DependencyInjection.Abstractions
│   │
│   ├── DentalManager.Infrastructure/
│   │   ├── Microsoft.EntityFrameworkCore (8.x)
│   │   ├── Npgsql.EntityFrameworkCore.PostgreSQL (8.x)
│   │   ├── Microsoft.AspNetCore.Identity.EntityFrameworkCore (8.x)
│   │   ├── Microsoft.AspNetCore.Authentication.JwtBearer (8.x)
│   │   ├── Serilog.AspNetCore (8.x)
│   │   └── SendGrid / MailKit (pour emails)
│   │
│   ├── DentalManager.WebUI/
│   │   ├── Microsoft.AspNetCore.Components.Web (8.x)
│   │   ├── Microsoft.AspNetCore.Components.WebAssembly (8.x) // Si WASM
│   │   ├── Radzen.Blazor / MudBlazor (UI Components)
│   │   └── FluentValidation.AspNetCore
│   │
│   └── DentalManager.Common/
│       └── (Aucun package externe)
│
└── tests/
    ├── xUnit (2.x)
    ├── Moq (4.x)
    ├── FluentAssertions (6.x)
    └── Microsoft.EntityFrameworkCore.InMemory (8.x)
```

### 7.2 NuGet Packages Recommandés

```xml
<!-- Application Layer -->
<PackageReference Include="MediatR" Version="12.2.0" />
<PackageReference Include="FluentValidation" Version="11.9.0" />
<PackageReference Include="Mapster" Version="7.4.0" />

<!-- Infrastructure Layer -->
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.4" />
<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="8.0.4" />
<PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" Version="8.0.4" />
<PackageReference Include="Serilog.AspNetCore" Version="8.0.1" />
<PackageReference Include="Serilog.Sinks.PostgreSQL" Version="2.0.3" />

<!-- WebUI Layer -->
<PackageReference Include="Radzen.Blazor" Version="5.0.3" />
<PackageReference Include="FluentValidation.AspNetCore" Version="11.3.0" />
```

---

## 8. Support Multi-Tenant

### 8.1 Stratégie

```
┌────────────────────────────────────────────────────────────────┐
│                     MULTI-TENANT STRATEGY                       │
├────────────────────────────────────────────────────────────────┤
│                                                                 │
│  Option 1: Shared Database, TenantId sur chaque table          │
│  ┌─────────────────┐                                           │
│  │     Tenant      │ ←─── Tous les tenants partagent la même   │
│  │     A, B, C     │     base de données                       │
│  └────────┬────────┘     TenantId = Guid dans chaque table     │
│           │                                                │
│           ▼                                                │
│  ┌─────────────────────────────────────────────────────┐     │
│  │  Patients (TenantId = A)                            │     │
│  │  ─────────────────────                              │     │
│  │  Patients (TenantId = B)                            │     │
│  │  ─────────────────────                              │     │
│  │  Patients (TenantId = C)                            │     │
│  └─────────────────────────────────────────────────────┘     │
│                                                                 │
│  ✅ Facile à implémenter                                        │
│  ✅ Migration unique                                            │
│  ⚠️ Performance moindre à grande échelle                       │
│  ⚠️ Isolation des données                                       │
│                                                                 │
└────────────────────────────────────────────────────────────────┘
```

### 8.2 Implémentation

```csharp
// Query Filter Global (Infrastructure)
public class TenantQueryFilter
{
    public static void Apply<T>(IQueryable<T> query, Guid tenantId) where T : ITenantEntity
    {
        query = query.Where(x => x.TenantId == tenantId);
    }
}

// Entity Interface
public interface ITenantEntity
{
    Guid TenantId { get; set; }
}

// Base Entity avec Tenant
public abstract class BaseEntity : ISoftDeletable, ITenantEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public bool IsDeleted { get; set; }
}

// Query Handler avec Filter
public class GetPatientsWithPaginationQueryHandler 
    : IRequestHandler<GetPatientsWithPaginationQuery, PagedResult<PatientListDto>>
{
    public async Task<PagedResult<PatientListDto>> Handle(...)
    {
        var query = _context.Patients
            .AsNoTracking()
            .Where(p => !p.IsDeleted)
            .Where(p => p.TenantId == _currentTenantService.TenantId); // ✅ Multi-tenant filter
    }
}
```

---

## 9. Features Transversales

### 9.1 Audit Trail

```csharp
// BaseEntity avec champs d'audit
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
}

// ICurrentUserService
public interface ICurrentUserService
{
    Guid UserId { get; }
    string? UserName { get; }
    Guid? TenantId { get; }
}

// DbContext SaveChanges avec Audit
public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    foreach (var entry in ChangeTracker.Entries<BaseEntity>())
    {
        switch (entry.State)
        {
            case EntityState.Added:
                entry.Entity.CreatedBy = _currentUser.UserId.ToString();
                entry.Entity.CreatedAt = _dateTime.Now;
                break;
            case EntityState.Modified:
                entry.Entity.ModifiedBy = _currentUser.UserId.ToString();
                entry.Entity.ModifiedAt = _dateTime.Now;
                break;
            case EntityState.Deleted:
                entry.Entity.IsDeleted = true;
                entry.Entity.DeletedBy = _currentUser.UserId.ToString();
                entry.Entity.DeletedAt = _dateTime.Now;
                entry.State = EntityState.Modified; // Soft delete
                break;
        }
    }
    return await base.SaveChangesAsync(cancellationToken);
}
```

### 9.2 Soft Delete

```csharp
// Global Query Filter
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Patient>().HasQueryFilter(p => !p.IsDeleted);
    modelBuilder.Entity<Appointment>().HasQueryFilter(p => !p.IsDeleted);
    modelBuilder.Entity<Invoice>().HasQueryFilter(p => !p.IsDeleted);
    
    base.OnModelCreating(modelBuilder);
}

// Ignore filter pour admin
public async Task<List<Patient>> GetAllPatientsIncludingDeletedAsync()
{
    return await _context.Patients
        .IgnoreQueryFilters()
        .Where(p => p.IsDeleted)
        .ToListAsync();
}
```

### 9.3 Logging Structuré

```csharp
// Program.cs
builder.Host.UseSerilog((context, configuration) => configuration
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .WriteTo.PostgreSQL(
        connectionString: context.Configuration.GetConnectionString("DefaultConnection"),
        tableName: "Logs",
        needAutoCreateTable: true)
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}"));

// Log in Handler
public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, Result<int>>
{
    private readonly ILogger<CreatePatientCommandHandler> _logger;
    
    public async Task<Result<int>> Handle(CreatePatientCommand request, CancellationToken ct)
    {
        _logger.LogInformation("Creating patient {FirstName} {LastName}", 
            request.FirstName, request.LastName);
        
        try
        {
            // ... logic
            _logger.LogInformation("Patient created successfully with ID {PatientId}", patient.Id);
            return Result<int>.Success(patient.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating patient {FirstName}", request.FirstName);
            throw;
        }
    }
}
```

### 9.4 Pagination Standard

```csharp
// Standard PagedResult
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; }
    public int TotalCount { get; }
    public int Page { get; }
    public int PageSize { get; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
    
    public PagedResult(IReadOnlyList<T> items, int totalCount, int page, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        Page = page;
        PageSize = pageSize;
    }
}

// Usage dans Query
public record GetPatientsWithPaginationQuery(
    string? SearchTerm = null,
    int Page = 1,
    int PageSize = 10,
    string OrderBy = "LastName",
    bool Ascending = true
) : IRequest<PagedResult<PatientListDto>>;
```

---

## 10. Rôles et Permissions

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                              ROLE MATRIX                                      │
├──────────────┬─────────┬─────────┬─────────┬─────────┬─────────┬──────────┤
│  Module      │  Admin  │ Dentist │ Secretary│ Cashier │ Stock   │ Accountant│
├──────────────┼─────────┼─────────┼─────────┼─────────┼─────────┼──────────┤
│ Patients     │    ✅    │   ✅    │   ✅    │   ❌    │   ❌    │    ❌     │
│ Appointments │    ✅    │   ✅    │   ✅    │   ❌    │   ❌    │    ❌     │
│ Consultations│    ✅    │   ✅    │   ❌    │   ❌    │   ❌    │    ❌     │
│ Invoicing    │    ✅    │   ✅    │   ✅    │   ✅    │   ❌    │    ✅     │
│ Stock        │    ✅    │   ❌    │   ❌    │   ❌    │   ✅    │    ❌     │
│ Purchases    │    ✅    │   ❌    │   ❌    │   ❌    │   ✅    │    ✅     │
│ Treasury     │    ✅    │   ❌    │   ✅    │   ✅    │   ❌    │    ✅     │
│ Reports      │    ✅    │   ✅    │   ✅    │   ✅    │   ✅    │    ✅     │
│ Settings     │    ✅    │   ❌    │   ❌    │   ❌    │   ❌    │    ❌     │
│ Users        │    ✅    │   ❌    │   ❌    │   ❌    │   ❌    │    ❌     │
└──────────────┴─────────┴─────────┴─────────┴─────────┴─────────┴──────────┘
```

---

## 📋 Checklist Avant Production

```markdown
✅ Architecture Clean Architecture implémentée
✅ Pattern CQRS avec MediatR
✅ Validation avec FluentValidation
✅ Multi-tenant support (optionnel)
✅ Audit trail & logging (Serilog)
✅ Soft delete implémenté
✅ Pagination & filtrage sur toutes les listes
✅ Rôles et permissions configurés
✅ Tests unitaires sur Domain et Application
✅ Tests d'intégration sur Infrastructure
✅ API Documentée (Swagger)
✅ Configuration via appsettings.json
✅ Gestion des erreurs global
✅ Health checks configurés
✅ Rate limiting (optionnel)
✅ Cache Redis (optionnel)
```

---

*Document généré pour DentalManager v1.0.0 - .NET 8 Clean Architecture*