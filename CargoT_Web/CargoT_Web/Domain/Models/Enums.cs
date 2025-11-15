namespace CargoT_Web.Domain.Models
{
    public enum Role
    {
        Admin = 1,
        Manager = 2,
        Driver = 3
    }

    public enum OrderStatus
    {
        Created = 1,
        Scheduled = 2,
        Assigned = 3,
        InTransit = 4,
        Completed = 5,
        Cancelled = 6
    }

    public enum PaymentStatus
    {
        Pending = 1,
        Paid = 2,
        Failed = 3,
        Refunded = 4
    }

    public enum PaymentMethod
    {
        Cash = 1,
        BankCard = 2,
        Invoice = 3,
        Online = 4
    }

}
