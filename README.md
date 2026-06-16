# 🦷 DentalManager - Application de Gestion de Cabinet Dentaire

> **Version:** 1.0.0 | **.NET 8** | **Clean Architecture + CQRS** | **Blazor**

Application web moderne de gestion de cabinet dentaire built with .NET 8, Blazor, Clean Architecture et CQRS pattern.

## 📋 Table des Matières

- [Fonctionnalités](#-fonctionnalités)
- [Architecture](#-architecture)
- [Prérequis](#-prérequis)
- [Installation](#-installation)
- [Structure du Projet](#-structure-du-projet)
- [Modules Métiers](#-modules-métiers)
- [API Endpoints](#-api-endpoints)
- [Développement](#-développement)
- [Déploiement](#-déploiement)

---

## ✨ Fonctionnalités

### Module Patients
- ✅ Gestion complète des dossiers patients
- ✅ Recherche et filtrage avancés
- ✅ Historique des visites
- ✅ Documents attachés
- ✅ Informations d'assurance

### Module Rendez-vous
- ✅ Planification de rendez-vous
- ✅ Calendrier visuel
- ✅ Rappels automatiques
- ✅ Gestion des conflits
- ✅ Statuts multiples

### Module Facturation
- ✅ Création de factures
- ✅ Gestion des paiements
- ✅ Suivi des impayés
- ✅ Multiple méthodes de paiement
- ✅ Génération PDF

### Module Stock
- ✅ Gestion du stock pharmacie
- ✅ Alertes de stock bas
- ✅ Suivi des dates d'expiration
- ✅ Mouvements de stock
- ✅ Commandes fournisseurs

### Module Trésorerie
- ✅ Suivi des flux de trésorerie
- ✅ Gestion des dépenses
- ✅ Rapports financiers
- ✅ Conciliation bancaire

### Administration
- ✅ Gestion des utilisateurs
- ✅ Rôles et permissions
- ✅ Paramètres du cabinet
- ✅ Audit trail
- ✅ Logs structurés

---

## 🏗️ Architecture

```
DentalManager/
├── DentalManager.Domain/          # Entités, Events, Value Objects
├── DentalManager.Application/     # CQRS Handlers, Use Cases
├── DentalManager.Infrastructure/  # EF Core, Repositories, Services
├── DentalManager.WebUI/           # Blazor UI
├── DentalManager.Common/          # Shared utilities
│
├── tests/
│   ├── DentalManager.Domain.UnitTests/
│   ├── DentalManager.Application.UnitTests/
│   └── DentalManager.Infrastructure.IntegrationTests/
│
└── docs/
    └── architecture.md
```

### Patterns Utilisés

| Pattern | Implémentation |
|---------|---------------|
| **CQRS** | MediatR Commands/Queries |
| **Repository** | IRepository<T> avec EF Core |
| **Unit of Work** | ApplicationDbContext |
| **Pipeline Behaviors** | Validation, Logging, Performance |
| **Factory** | Entity.Create() methods |
| **Soft Delete** | ISoftDeletable interface |
| **Multi-Tenant** | ITenantEntity avec Query Filters |
| **Audit** | BaseEntity avec CreatedBy/ModifiedBy |

---

## 📦 Prérequis

- .NET 8 SDK
- PostgreSQL 15+
- Visual Studio 2022 17.8+ ou VS Code
- Git

---

## 🚀 Installation

### 1. Cloner le repository

```bash
git clone https://github.com/your-repo/DentalManager.git
cd DentalManager
```

### 2. Créer la base de données

```bash
# Créer la base PostgreSQL
createdb -U postgres dentalmanager

# Ou via pgAdmin / DBeaver
```

### 3. Configurer la connexion

Créer `src/DentalManager.WebUI/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=dentalmanager;Username=postgres;Password=yourpassword"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLong!",
    "Issuer": "DentalManager",
    "Audience": "DentalManager.Client"
  },
  "Serilog": {
    "WriteTo": [
      { "Name": "PostgreSQL", "Args": { "connectionString": "..." } }
    ]
  }
}
```

### 4. Appliquer les migrations

```bash
cd src/DentalManager.WebUI
dotnet ef database update
```

### 5. Lancer l'application

```bash
dotnet run
```

Ouvrir https://localhost:5001 ou http://localhost:5000

---

## 📁 Structure du Projet

### Domain Layer (Core Business Logic)

```
Domain/
├── Entities/           # Patient, Appointment, Invoice, etc.
├── ValueObjects/      # Money, Address, PhoneNumber
├── Enums/            # Gender, AppointmentStatus, etc.
├── Events/           # Domain events
├── Interfaces/       # Repository contracts
└── Exceptions/       # Domain exceptions
```

**Règles:**
- Aucune dépendance externe
- 100% business logic pur
- Entities avec methods de domaine

### Application Layer (Use Cases)

```
Application/
├── Features/
│   ├── Patients/
│   │   ├── Commands/
│   │   │   ├── CreatePatient/
│   │   │   ├── UpdatePatient/
│   │   │   └── DeletePatient/
│   │   └── Queries/
│   │       ├── GetPatientById/
│   │       └── GetPatientsWithPagination/
│   └── ...
├── Common/
│   ├── Interfaces/   # IApplicationDbContext, ICurrentUserService
│   ├── Models/       # PagedResult, Result
│   ├── Behaviors/    # Pipeline behaviors
│   └── Mappings/     # Mapster config
```

### Infrastructure Layer

```
Infrastructure/
├── Data/
│   ├── ApplicationDbContext.cs
│   └── Configurations/   # EF Core configs
├── Repositories/        # Repository implementations
├── Services/            # Email, PDF, etc.
├── Identity/           # Auth implementation
└── Logging/            # Serilog config
```

### WebUI Layer

```
WebUI/
├── Pages/           # Razor Pages
├── Components/     # Blazor Components
├── Areas/          # Admin area
├── Services/       # API clients
└── Shared/        # Layouts, NavMenu
```

---

## 🏥 Modules Métiers

| Module | Entités Principales | Commandes | Queries |
|--------|---------------------|-----------|---------|
| **Patients** | Patient | Create, Update, Delete, Import | GetById, Search, List |
| **Rendez-vous** | Appointment | Create, Update, Cancel, Reschedule | GetByDate, GetCalendar, GetAvailable |
| **Consultations** | Consultation, Act | Create, AddAct, Close | GetByPatient, GetMedicalHistory |
| **Facturation** | Invoice, Payment | Create, Issue, RecordPayment, Cancel | GetByPatient, GetOverdue, GetReport |
| **Stock** | StockItem, Movement | Add, Adjust, Transfer | GetLowStock, GetExpiring |
| **Achats** | PurchaseOrder, Supplier | Create, Approve, Receive | GetPending, GetBySupplier |
| **Trésorerie** | CashMovement, Expense | RecordIncome, RecordExpense | GetCashFlow, GetBalance |
| **Utilisateurs** | User, Role | Create, Update, AssignRole | GetAll, GetByRole |

---

## 🔌 API Endpoints

### Patients

```
GET    /api/patients                    # Liste paginée
GET    /api/patients/{id}               # Détail patient
POST   /api/patients                    # Créer patient
PUT    /api/patients/{id}               # Modifier patient
DELETE /api/patients/{id}                # Supprimer patient
GET    /api/patients/search?q=           # Recherche
```

### Appointments

```
GET    /api/appointments                # Liste
GET    /api/appointments/{id}           # Détail
POST   /api/appointments                # Créer
PUT    /api/appointments/{id}           # Modifier
DELETE /api/appointments/{id}           # Annuler
GET    /api/appointments/calendar?date= # Calendrier
GET    /api/appointments/slots?date=    # Créneaux disponibles
```

### Invoices

```
GET    /api/invoices                    # Liste
GET    /api/invoices/{id}               # Détail avec lignes
POST   /api/invoices                    # Créer facture
POST   /api/invoices/{id}/issue        # Émettre
POST   /api/invoices/{id}/payment      # Enregistrer paiement
POST   /api/invoices/{id}/cancel       # Annuler
GET    /api/invoices/overdue           # Impayés
```

---

## 💻 Développement

### Commandes Utiles

```bash
# Ajouter une migration
dotnet ef migrations add "AddPatientPhone" --project src/DentalManager.Infrastructure --startup-project src/DentalManager.WebUI

# Appliquer les migrations
dotnet ef database update --project src/DentalManager.Infrastructure --startup-project src/DentalManager.WebUI

# Lancer les tests
dotnet test

# Build release
dotnet publish -c Release --output ./publish

# Créer une nouvelle entité
dotnet new classlib -n DentalManager.Domain.Entities.Patient -o src/DentalManager.Domain/Entities/Patient
```

### Convention de Nommage

| Type | Convention | Exemple |
|------|------------|---------|
| Entity | PascalCase | `Patient.cs` |
| Command | `{Action}{Entity}Command.cs` | `CreatePatientCommand.cs` |
| Query | `{Action}{Entity}Query.cs` | `GetPatientByIdQuery.cs` |
| Handler | `{Command/Query}Handler.cs` | `CreatePatientCommandHandler.cs` |
| DTO | `{Entity}{Purpose}Dto.cs` | `PatientListDto.cs` |
| Validator | `{Command}Validator.cs` | `CreatePatientCommandValidator.cs` |

### Structure d'un Feature Module

```
Features/Patients/
├── Commands/
│   ├── CreatePatient/
│   │   ├── CreatePatientCommand.cs
│   │   ├── CreatePatientCommandValidator.cs
│   │   └── CreatePatientCommandHandler.cs
│   ├── UpdatePatient/
│   └── DeletePatient/
├── Queries/
│   ├── GetPatientById/
│   │   ├── GetPatientByIdQuery.cs
│   │   └── GetPatientByIdQueryHandler.cs
│   └── GetPatientsWithPagination/
├── DTOs/
│   ├── PatientDto.cs
│   └── PatientListDto.cs
└── Mappings/
    └── PatientMappingProfile.cs
```

---

## 🐳 Déploiement

### Docker

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/DentalManager.WebUI/", "DentalManager.WebUI/"]
COPY ["src/DentalManager.Application/", "DentalManager.Application/"]
COPY ["src/DentalManager.Domain/", "DentalManager.Domain/"]
COPY ["src/DentalManager.Infrastructure/", "DentalManager.Infrastructure/"]
COPY ["src/DentalManager.Common/", "DentalManager.Common/"]
RUN dotnet restore "DentalManager.WebUI/DentalManager.WebUI.csproj"
RUN dotnet publish "DentalManager.WebUI/DentalManager.WebUI.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DentalManager.WebUI.dll"]
```

### Docker Compose

```yaml
version: '3.8'

services:
  web:
    build: .
    ports:
      - "5000:80"
    environment:
      - ConnectionStrings__DefaultConnection=Host=db;Database=dentalmanager;Username=postgres;Password=secret
    depends_on:
      - db
  
  db:
    image: postgres:15
    environment:
      POSTGRES_PASSWORD: secret
      POSTGRES_DB: dentalmanager
    volumes:
      - postgres_data:/var/lib/postgresql/data

volumes:
  postgres_data:
```

---

## 📊 Diagrammes

### Flux CQRS

```
┌──────────┐     ┌──────────┐     ┌───────────────────┐     ┌────────────────┐
│  Client  │────▶│  MediatR │────▶│ Pipeline Behaviors │────▶│    Handler     │
│  (Blazor)│     │  (Bus)   │     │ (Validation, Log) │     │ (Command/Query)│
└──────────┘     └──────────┘     └───────────────────┘     └───────┬────────┘
                                                                    │
                    ┌──────────────────────────────────────────────┘
                    │
                    ▼
          ┌─────────────────┐
          │   Application   │
          │   DbContext     │
          └────────┬────────┘
                   │
                   ▼
          ┌─────────────────┐
          │   PostgreSQL    │
          └─────────────────┘
```

---

## 📝 License

MIT License - voir [LICENSE](LICENSE) pour plus de détails.

---

## 🤝 Contribution

1. Fork le projet
2. Créer une branche feature (`git checkout -b feature/AmazingFeature`)
3. Commit (`git commit -m 'Add AmazingFeature'`)
4. Push (`git push origin feature/AmazingFeature`)
5. Ouvrir un Pull Request

---

**🦷 DentalManager - Logiciel de gestion de cabinet dentaire moderne**