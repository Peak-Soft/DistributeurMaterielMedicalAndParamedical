using Mapster;
using DentalManager.Domain.Entities;

namespace DentalManager.Application.Common;

public static class MappingRegistrar
{
    public static void Register(TypeAdapterConfig config)
    {
        // Stock Items
        config.NewConfig<StockItem, Features.Stock.Items.DTOs.StockItemDto>();
        
        // Stock Movements
        config.NewConfig<StockMovement, Features.Stock.Items.DTOs.StockMovementDto>();
        
        // Purchase Orders
        config.NewConfig<PurchaseOrder, Features.Purchases.Orders.DTOs.PurchaseOrderDto>();
        config.NewConfig<PurchaseOrderLine, Features.Purchases.Orders.DTOs.PurchaseOrderLineDto>();
        
        // Invoices
        config.NewConfig<Invoice, Features.Invoices.DTOs.InvoiceDto>();
        config.NewConfig<InvoiceLine, Features.Invoices.DTOs.InvoiceLineDto>();
        config.NewConfig<Payment, Features.Invoices.DTOs.PaymentDto>();
        
        // Treasury
        config.NewConfig<CashMovement, Features.Treasury.Movements.DTOs.CashMovementDto>();
        
        // Counters
        config.NewConfig<Counter, Features.Counters.DTOs.CounterDto>();
        
        // Categories
        config.NewConfig<StockCategory, Features.MasterData.Categories.DTOs.StockCategoryDto>();
        config.NewConfig<ActCategory, Features.MasterData.Categories.DTOs.ActCategoryDto>();
        config.NewConfig<ExpenseCategory, Features.MasterData.Categories.DTOs.ExpenseCategoryDto>();
        
        // Users
        config.NewConfig<User, Features.Users.DTOs.UserDto>();
        
        // Patients
        config.NewConfig<Patient, Features.Patients.PatientDetailDto>();
    }
}
