namespace DentalManager.Domain.Enums;

public enum Gender
{
    Male = 1,
    Female = 2,
    Other = 3
}

public enum AppointmentStatus
{
    Scheduled = 1,
    Confirmed = 2,
    InProgress = 3,
    Completed = 4,
    Cancelled = 5,
    NoShow = 6
}

public enum AppointmentType
{
    Consultation = 1,
    FollowUp = 2,
    Urgent = 3,
    Procedure = 4,
    Emergency = 5
}

public enum ConsultationStatus
{
    InProgress = 1,
    Completed = 2,
    Cancelled = 3
}

public enum PatientStatus
{
    Active = 1,
    Inactive = 2,
    Deceased = 3
}

public enum InvoiceStatus
{
    Draft = 1,
    Validated = 2,
    Paid = 3,
    PartiallyPaid = 4,
    Overdue = 5,
    Cancelled = 6
}

public enum PaymentMethod
{
    Cash = 1,
    Card = 2,
    Check = 3,
    BankTransfer = 4,
    Insurance = 5,
    Multiple = 6
}

public enum StockMovementType
{
    PurchaseReceipt = 1,
    Sale = 2,
    Adjustment = 3,
    Transfer = 4,
    Return = 5,
    ReturnToSupplier = 6,
    Sample = 7,
    Damaged = 8,
    Expiry = 9
}

public enum StockStatus
{
    InStock = 1,
    LowStock = 2,
    OutOfStock = 3,
    Expired = 4
}

public enum UserRole
{
    Admin = 1,
    Dentist = 2,
    Secretary = 3,
    Cashier = 4,
    StockManager = 5,
    Accountant = 6
}

public enum DocumentStatus
{
    Draft = 1,
    Active = 2,
    Archived = 3,
    Cancelled = 4
}

public enum UOM
{
    Unit = 1,
    Box = 2,
    Pack = 3,
    Bottle = 4,
    Tube = 5,
    Kit = 6,
    kg = 7,
    L = 8,
    m = 9
}

public enum PurchaseOrderStatus
{
    Draft = 1,
    Sent = 2,
    PartiallyReceived = 3,
    Received = 4,
    Cancelled = 5
}

public enum ReceiptStatus
{
    Pending = 1,
    Completed = 2,
    Cancelled = 3
}
