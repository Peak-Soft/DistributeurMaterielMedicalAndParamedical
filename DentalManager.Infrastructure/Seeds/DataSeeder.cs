using DentalManager.Domain.Entities;
using DentalManager.Domain.Enums;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DentalManager.Infrastructure.Seeds;

public interface IDataSeeder
{
    Task SeedAsync(CancellationToken ct = default);
    Task EnsureDatabaseCreatedAsync(CancellationToken ct = default);
}

public class DataSeeder : IDataSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(ApplicationDbContext context, ILogger<DataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task EnsureDatabaseCreatedAsync(CancellationToken ct = default)
    {
        await _context.Database.EnsureCreatedAsync(ct);
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await _context.Users.AnyAsync(ct))
        {
            _logger.LogInformation("Database already seeded. Skipping.");
            return;
        }

        _logger.LogInformation("Seeding database...");

        var tenantId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        // Admin User
        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            FirstName = "Administrateur",
            LastName = "Système",
            Email = "admin@dentalmanager.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Role = UserRole.Admin,
            TenantId = tenantId,
            IsActive = true,
            CreatedAt = now,
            CreatedBy = "system"
        };
        _context.Users.Add(adminUser);

        // Stock Categories
        var categories = new List<StockCategory>
        {
            new() { Id = Guid.NewGuid(), Code = "CONSO", Name = "Consommables", Description = "Gants, masques, compresses", Color = "#4CAF50", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "PROTH", Name = "Prothèses", Description = "Matériaux de prothèse", Color = "#2196F3", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "INSTR", Name = "Instruments", Description = "Instruments chirurgicaux", Color = "#FF9800", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "MÉDIC", Name = "Médicaments", Description = "Produits médicamenteux", Color = "#F44336", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "HYGI", Name = "Hygiène", Description = "Produits d'hygiène", Color = "#9C27B0", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
        };
        _context.StockCategories.AddRange(categories);

        // Measurement Units
        var units = new List<MeasurementUnit>
        {
            new() { Id = Guid.NewGuid(), Code = "BOX", Name = "Boîte", Symbol = "bx", Description = "Boîte / Unité de conditionnement", IsDecimal = false, DecimalPlaces = 0, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "PKT", Name = "Paquet", Symbol = "pqt", Description = "Paquet", IsDecimal = false, DecimalPlaces = 0, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "U", Name = "Unité", Symbol = "u", Description = "Unité", IsDecimal = false, DecimalPlaces = 0, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "KG", Name = "Kilogramme", Symbol = "kg", Description = "Kilogramme", IsDecimal = true, DecimalPlaces = 3, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "L", Name = "Litre", Symbol = "L", Description = "Litre", IsDecimal = true, DecimalPlaces = 2, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
        };
        _context.MeasurementUnits.AddRange(units);

        // VAT Rates
        var vatRates = new List<VatRate>
        {
            new() { Id = Guid.NewGuid(), Code = "TVA20", Name = "TVA 20%", Rate = 0.20m, Description = "Taux normal", IsDefault = true, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "TVA14", Name = "TVA 14%", Rate = 0.14m, Description = "Taux intermédiaire", IsDefault = false, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "TVA7", Name = "TVA 7%", Rate = 0.07m, Description = "Taux réduit", IsDefault = false, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "EXO", Name = "Exonéré", Rate = 0m, Description = "Exonéré de TVA", IsDefault = false, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
        };
        _context.VatRates.AddRange(vatRates);

        // Stock Items
        var stockItems = new List<StockItem>
        {
            new() { Id = Guid.NewGuid(), Code = "GANT-NIT-S", Name = "Gants nitrile bleu S", CategoryId = categories[0].Id, UnitId = units[0].Id, VatRateId = vatRates[0].Id, PurchasePrice = 5.50m, SellingPrice = 8.90m, CurrentStock = 50, ReorderLevel = 10, MinStockLevel = 5, MaxStockLevel = 100, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "GANT-NIT-M", Name = "Gants nitrile bleu M", CategoryId = categories[0].Id, UnitId = units[0].Id, VatRateId = vatRates[0].Id, PurchasePrice = 5.50m, SellingPrice = 8.90m, CurrentStock = 45, ReorderLevel = 10, MinStockLevel = 5, MaxStockLevel = 100, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "GANT-NIT-L", Name = "Gants nitrile bleu L", CategoryId = categories[0].Id, UnitId = units[0].Id, VatRateId = vatRates[0].Id, PurchasePrice = 5.50m, SellingPrice = 8.90m, CurrentStock = 40, ReorderLevel = 10, MinStockLevel = 5, MaxStockLevel = 100, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "MASK-CHIR", Name = "Masques chirurgicaux", CategoryId = categories[0].Id, UnitId = units[0].Id, VatRateId = vatRates[0].Id, PurchasePrice = 3.20m, SellingPrice = 5.50m, CurrentStock = 60, ReorderLevel = 15, MinStockLevel = 5, MaxStockLevel = 200, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "COMPR-5X5", Name = "Compresses stériles 5x5", CategoryId = categories[0].Id, UnitId = units[1].Id, VatRateId = vatRates[0].Id, PurchasePrice = 2.10m, SellingPrice = 3.80m, CurrentStock = 80, ReorderLevel = 20, MinStockLevel = 10, MaxStockLevel = 300, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "SERING-5ML", Name = "Seringues 5ml", CategoryId = categories[0].Id, UnitId = units[1].Id, VatRateId = vatRates[0].Id, PurchasePrice = 4.80m, SellingPrice = 7.50m, CurrentStock = 30, ReorderLevel = 10, MinStockLevel = 5, MaxStockLevel = 150, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
        };
        _context.StockItems.AddRange(stockItems);

        // Expense Categories
        var expenseCategories = new List<ExpenseCategory>
        {
            new() { Id = Guid.NewGuid(), Code = "FOURN", Name = "Fournitures", Description = "Achats de fournitures", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "LOYER", Name = "Loyer", Description = "Loyer du cabinet", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "ÉLEC", Name = "Électricité", Description = "Factures d'électricité", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "SALAIRE", Name = "Salaires", Description = "Rémunérations du personnel", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "CARBU", Name = "Carburant", Description = "Frais de déplacement", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "DIVERS", Name = "Divers", Description = "Charges diverses", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
        };
        _context.ExpenseCategories.AddRange(expenseCategories);

        // Act Categories
        var actCategories = new List<ActCategory>
        {
            new() { Id = Guid.NewGuid(), Code = "CONS", Name = "Consultation", Description = "Consultations générales", Color = "#2196F3", DisplayOrder = 1, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "SOINS", Name = "Soins", Description = "Soins dentaires", Color = "#4CAF50", DisplayOrder = 2, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "PROTH", Name = "Prothèse", Description = "Travaux de prothèse", Color = "#FF9800", DisplayOrder = 3, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "ORTHO", Name = "Orthodontie", Description = "Traitements orthodontiques", Color = "#9C27B0", DisplayOrder = 4, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
        };
        _context.ActCategories.AddRange(actCategories);

        // Acts
        var acts = new List<Act>
        {
            new() { Id = Guid.NewGuid(), Code = "CONS-GEN", Name = "Consultation générale", CategoryId = actCategories[0].Id, DefaultPrice = 30.00m, Description = "Consultation de contrôle", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "CONS-SPÉ", Name = "Consultation spécialisée", CategoryId = actCategories[0].Id, DefaultPrice = 50.00m, Description = "Consultation avec diagnostic approfondi", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "DÉTAR", Name = "Détartrage", CategoryId = actCategories[1].Id, DefaultPrice = 45.00m, Description = "Nettoyage et détartrage", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "OBTUR", Name = "Obturation (plombage)", CategoryId = actCategories[1].Id, DefaultPrice = 60.00m, Description = "Traitement de carie", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "DÉVIT", Name = "Dévitalisation", CategoryId = actCategories[1].Id, DefaultPrice = 120.00m, Description = "Traitement canalaire", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "EXTRAC", Name = "Extraction simple", CategoryId = actCategories[1].Id, DefaultPrice = 35.00m, Description = "Extraction dentaire simple", TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
        };
        _context.Acts.AddRange(acts);

        // Suppliers
        var suppliers = new List<Supplier>
        {
            new() { Id = Guid.NewGuid(), Code = "FRN001", Name = "Dental Supply Co.", ContactPerson = "Jean Dupont", Phone = "+33 1 23 45 67 89", Email = "contact@dentalsupply.fr", Address = "123 Rue de la Santé, 75014 Paris", TaxId = "FR12345678901", PaymentTerms = 30, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Code = "FRN002", Name = "MediMatériaux SAS", ContactPerson = "Marie Martin", Phone = "+33 4 56 78 90 12", Email = "info@medimateriaux.fr", Address = "45 Avenue du Progrès, 69001 Lyon", TaxId = "FR98765432109", PaymentTerms = 45, TenantId = tenantId, CreatedAt = now, CreatedBy = "system" },
        };
        _context.Suppliers.AddRange(suppliers);

        // Counters
        var counters = new List<Counter>
        {
            new() { Id = Guid.NewGuid(), Type = "INV", Prefix = "INV", CurrentValue = 0, Padding = 5, ResetAnnually = true, Year = DateTime.Now.Year, TenantId = tenantId },
            new() { Id = Guid.NewGuid(), Type = "PAT", Prefix = "PAT", CurrentValue = 0, Padding = 5, ResetAnnually = false, Year = DateTime.Now.Year, TenantId = tenantId },
            new() { Id = Guid.NewGuid(), Type = "PO", Prefix = "PO", CurrentValue = 0, Padding = 5, ResetAnnually = true, Year = DateTime.Now.Year, TenantId = tenantId },
            new() { Id = Guid.NewGuid(), Type = "CIN", Prefix = "CIN", CurrentValue = 0, Padding = 5, ResetAnnually = true, Year = DateTime.Now.Year, TenantId = tenantId },
            new() { Id = Guid.NewGuid(), Type = "CEX", Prefix = "CEX", CurrentValue = 0, Padding = 5, ResetAnnually = true, Year = DateTime.Now.Year, TenantId = tenantId },
            new() { Id = Guid.NewGuid(), Type = "PAY", Prefix = "PAY", CurrentValue = 0, Padding = 5, ResetAnnually = true, Year = DateTime.Now.Year, TenantId = tenantId },
        };
        _context.Counters.AddRange(counters);

        await _context.SaveChangesAsync("system", ct);
        _logger.LogInformation("Database seeded successfully. Tenant: {TenantId}", tenantId);
    }
}
