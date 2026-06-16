namespace DentalManager.Domain.Entities;

// ===== Measurement Unit (Unité de mesure) =====
public class MeasurementUnit : BaseEntity, ISoftDeletable, ITenantEntity
{
    public string Code { get; set; } = null!;        // ex: "U", "KG", "L", "M"
    public string Name { get; set; } = null!;        // ex: "Unité", "Kilogramme", "Litre"
    public string? Symbol { get; set; }              // ex: "u", "kg", "L", "m"
    public string? Description { get; set; }
    public bool IsDecimal { get; set; }              // true = décimal (kg), false = entier (u)
    public int DecimalPlaces { get; set; } = 2;
    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Guid TenantId { get; set; }

    public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}

// ===== Packaging (Conditionnement) =====
public class Packaging : BaseEntity, ISoftDeletable, ITenantEntity
{
    public string Code { get; set; } = null!;        // ex: "BOÎTE", "FLACON", "SACHET"
    public string Name { get; set; } = null!;        // ex: "Boîte de 100", "Flacon 500ml"
    public string? Description { get; set; }
    public int UnitsPerPackage { get; set; } = 1;    // nombre d'unités par colis
    public decimal PackageWeight { get; set; }       // poids en kg
    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Guid TenantId { get; set; }

    public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}

// ===== Client (Customer) =====
public class Client : BaseEntity, ISoftDeletable, ITenantEntity
{
    public string Code { get; set; } = null!;        // ex: "CLI-00001"
    public string Type { get; set; } = "Particulier"; // Particulier | Société | Assurance
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? CompanyName { get; set; }
    public string? Ice { get; set; }                 // ICE pour le Maroc
    public string? Rc { get; set; }                  // Registre de commerce
    public string? If { get; set; }                  // Identifiant fiscal
    public string? Cin { get; set; }                 // Carte d'identité nationale
    public DateTime? BirthDate { get; set; }
    public string? Gender { get; set; }
    public string Phone { get; set; } = null!;
    public string? Phone2 { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; } = "Maroc";
    public string? Notes { get; set; }

    // Facturation
    public Guid? VatRateId { get; set; }
    public int PaymentDays { get; set; } = 30;
    public decimal CreditLimit { get; set; }

    // Assurance
    public string? InsuranceName { get; set; }
    public string? InsurancePolicyNumber { get; set; }
    public decimal InsuranceRefundRate { get; set; }

    public bool IsActive { get; set; } = true;
    public decimal TotalPurchases { get; set; }
    public decimal OutstandingBalance { get; set; }
    public DateTime? LastPurchaseDate { get; set; }

    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Guid TenantId { get; set; }

    // Navigation
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}

// ===== Currency (Devise) =====
public class Currency : BaseEntity, ISoftDeletable, ITenantEntity
{
    public string Code { get; set; } = null!;        // ex: "MAD", "EUR", "USD"
    public string Name { get; set; } = null!;        // ex: "Dirham marocain"
    public string? Symbol { get; set; }              // ex: "DH", "€", "$"
    public string? IsoCode { get; set; }             // ISO 4217: 504, 978, 840
    public decimal ExchangeRateToBase { get; set; } = 1m;  // taux vs devise de base
    public bool IsBaseCurrency { get; set; }         // true = devise de base du cabinet
    public bool IsActive { get; set; } = true;
    public DateTime? RateUpdatedAt { get; set; }

    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Guid TenantId { get; set; }
}

// ===== Vat Rate (Taux de TVA) =====
public class VatRate : BaseEntity, ISoftDeletable, ITenantEntity
{
    public string Code { get; set; } = null!;        // ex: "TVA20", "TVA14", "EXO"
    public string Name { get; set; } = null!;        // ex: "TVA 20%", "TVA réduite 14%"
    public decimal Rate { get; set; }                // ex: 0.20m, 0.14m, 0.00m
    public string? Description { get; set; }
    public bool IsDefault { get; set; }              // taux par défaut
    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Guid TenantId { get; set; }

    public ICollection<Client> Clients { get; set; } = new List<Client>();
    public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}

// ===== Fiscal Year (Exercice) =====
public class FiscalYear : BaseEntity, ISoftDeletable, ITenantEntity
{
    public int Year { get; set; }                    // ex: 2026
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = "Ouvert";   // Ouvert | Clôturé | En cours
    public string? ClosingNotes { get; set; }
    public DateTime? ClosedAt { get; set; }
    public string? ClosedBy { get; set; }

    // Résultats
    public decimal TotalRevenue { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetResult => TotalRevenue - TotalExpenses;

    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Guid TenantId { get; set; }
}

// ===== Company (Société) =====
public class Company : BaseEntity, ISoftDeletable, ITenantEntity
{
    public string Name { get; set; } = null!;
    public string? TradeName { get; set; }           // nom commercial
    public string? Ice { get; set; }
    public string? Rc { get; set; }
    public string? If { get; set; }
    public string? Patent { get; set; }
    public string? Cnss { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; } = "Maroc";

    // Logos
    public string? LogoPath { get; set; }
    public string? StampPath { get; set; }

    public Guid BaseCurrencyId { get; set; }
    public int CurrentFiscalYear { get; set; }

    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Guid TenantId { get; set; }

    // Navigation
    public Currency BaseCurrency { get; set; } = null!;
}

// ===== Settings (Paramètres de base) =====
public class Setting : BaseEntity, ISoftDeletable, ITenantEntity
{
    public string Key { get; set; } = null!;         // ex: "INVOICE_PREFIX", "COMPANY_NAME"
    public string Value { get; set; } = null!;
    public string? Category { get; set; }            // ex: "FACTURATION", "CABINET", "STOCK"
    public string? Description { get; set; }
    public string DataType { get; set; } = "string"; // string | number | boolean | date
    public bool IsReadOnly { get; set; }             // ne peut pas être modifié

    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Guid TenantId { get; set; }
}