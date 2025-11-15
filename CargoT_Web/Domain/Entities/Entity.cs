using CargoT_Web.Domain.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CargoT_Web.Domain.Entities
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

    public class UserLevel : BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Column(TypeName = "decimal(5,2)")]
        public decimal DiscountPercent { get; set; }
        public int RequiredOrdersCount { get; set; }
    }

    public class User : BaseEntity
    {
        [Required, MaxLength(200)]
        public string Email { get; set; }
        [Required, MaxLength(200)]
        public string PasswordHash { get; set; }
        [MaxLength(100)]
        public string FirstName { get; set; }
        [MaxLength(100)]
        public string LastName { get; set; }
        public Role Role { get; set; }
        public int? UserLevelId { get; set; }
        public UserLevel UserLevel { get; set; }
        [MaxLength(500)]
        public string RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }
        [MaxLength(50)]
        public string Phone { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class Client : BaseEntity
    {
        [Required, MaxLength(200)]
        public string FullName { get; set; }
        [MaxLength(200)]
        public string CompanyName { get; set; }
        [MaxLength(50)]
        public string Phone { get; set; }
        [MaxLength(200)]
        public string Email { get; set; }
        public int? DiscountProgramId { get; set; }
        public DiscountProgram DiscountProgram { get; set; }
        public ICollection<Order> Orders { get; set; }
    }

    public class Address : BaseEntity
    {
        [MaxLength(500)]
        public string Street { get; set; }
        [MaxLength(200)]
        public string City { get; set; }
        [MaxLength(50)]
        public string PostalCode { get; set; }
        [MaxLength(100)]
        public string Region { get; set; }
        [MaxLength(100)]
        public string Country { get; set; }
        [Column(TypeName = "decimal(9,6)")]
        public decimal? Latitude { get; set; }
        [Column(TypeName = "decimal(9,6)")]
        public decimal? Longitude { get; set; }
    }

    public class VehicleType : BaseEntity
    {
        [Required, MaxLength(200)]
        public string Name { get; set; }
        public int MaxLoadKg { get; set; }
        [Column(TypeName = "decimal(10,3)")]
        public decimal MaxVolumeM3 { get; set; }
        [MaxLength(500)]
        public string Description { get; set; }
    }

    public class Vehicle : BaseEntity
    {
        [Required, MaxLength(50)]
        public string PlateNumber { get; set; }
        [MaxLength(200)]
        public string Model { get; set; }
        public int VehicleTypeId { get; set; }
        public VehicleType VehicleType { get; set; }
        public bool IsAvailable { get; set; } = true;
    }

    public class DriverLevel : BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        public int MinExperienceYears { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal BaseSalary { get; set; }
        [Column(TypeName = "decimal(5,2)")]
        public decimal SalaryMultiplier { get; set; }
    }

    public class DriverProfile : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }
        public int DriverLevelId { get; set; }
        public DriverLevel DriverLevel { get; set; }
        public int ExperienceYears { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal CurrentSalary { get; set; }
        [MaxLength(50)]
        public string LicenseNumber { get; set; }
        public DateTime? LicenseExpiry { get; set; }
        public int? VehicleId { get; set; }
        public Vehicle Vehicle { get; set; }
    }

    public class DiscountProgram : BaseEntity
    {
        [Required, MaxLength(200)]
        public string Name { get; set; }
        [Column(TypeName = "decimal(5,2)")]
        public decimal Percent { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? FixedAmount { get; set; }
        public int? MinOrdersCount { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ICollection<Client> Clients { get; set; }
    }

    public class Order : BaseEntity
    {
        [MaxLength(100)]
        public string OrderNumber { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public int StartPointId { get; set; }
        public Address StartPoint { get; set; }
        public int EndPointId { get; set; }
        public Address EndPoint { get; set; }
        public int? VehicleTypeId { get; set; }
        public VehicleType VehicleType { get; set; }
        public int? AssignedDriverId { get; set; }
        public DriverProfile AssignedDriver { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal WeightKg { get; set; }
        [Column(TypeName = "decimal(10,3)")]
        public decimal VolumeM3 { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Created;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalPrice { get; set; }
        public DateTime? ScheduledAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public ICollection<Payment> Payments { get; set; }
        public ICollection<Feedback> Feedbacks { get; set; }
    }

    public class Payment : BaseEntity
    {
        public int OrderId { get; set; }
        public Order Order { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime? PaidAt { get; set; }
        [MaxLength(200)]
        public string TransactionReference { get; set; }
    }

    public class Feedback : BaseEntity
    {
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int? ClientId { get; set; }
        public Client Client { get; set; }
        public int Rating { get; set; }
        [MaxLength(2000)]
        public string Comment { get; set; }
    }

    public class Invoice : BaseEntity
    {
        public int OrderId { get; set; }
        public Order Order { get; set; }
        [MaxLength(100)]
        public string InvoiceNumber { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public DateTime IssuedAt { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class SystemLog : BaseEntity
    {
        [MaxLength(50)]
        public string Level { get; set; }
        [MaxLength(1000)]
        public string Message { get; set; }
        [MaxLength(2000)]
        public string Detail { get; set; }
    }
}
