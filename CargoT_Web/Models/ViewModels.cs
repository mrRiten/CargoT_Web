using CargoT_Web.Domain.Entities;
using CargoT_Web.Domain.Models;

namespace CargoT_Web.Models
{
    public class ManagerOrdersViewModel
    {
        public List<Order> Orders { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public Order SelectedOrder { get; set; }

        public OrderStatus? FilterStatus { get; set; }
        public DateTime? FilterDate { get; set; }
    }

    public class ManagerTransportViewModel
    {
        public List<VehicleDto> Vehicles { get; set; }
        public List<VehicleType> VehicleTypes { get; set; }
        public int? FilterTypeId { get; set; }
    }

    public class ManagerAddressViewModel
    {
        public List<AddressDto> Addresses { get; set; }
    }

    public class ManagerClientViewModel
    {
        public List<ClientDto> Clients { get; set; }
        public List<DiscountProgram> DiscountPrograms { get; set; }
    }

    public class DriverOrdersViewModel
    {
        public OrderViewModel CurrentOrder { get; set; }
        public List<OrderViewModel> PlannedOrders { get; set; } = new();
        public List<OrderViewModel> CompletedOrders { get; set; } = new();
    }

    public class OrderViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ClientName { get; set; }
        public string Address { get; set; }
        public string Status { get; set; }
    }

    public class ChangeStatusRequest
    {
        public int OrderId { get; set; }
        public int Status { get; set; }
    }

    public class TakeRouteRequest
    {
        public int OrderId { get; set; }
    }

    public class AvailableRouteViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ClientName { get; set; }
        public string Address { get; set; }

        public decimal Weight { get; set; }
        public decimal Volume { get; set; }

        public string Status { get; set; }

        public string VehicleTypeName { get; set; }
        public int MaxLoad { get; set; }
        public decimal MaxVolume { get; set; }

        public bool CanFitWeight { get; set; }
        public bool CanFitVolume { get; set; }
    }

    public class DriverProfileViewModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public string LevelName { get; set; }
        public int ExperienceYears { get; set; }
        public decimal CurrentSalary { get; set; }

        public string VehicleName { get; set; }
        public string PlateNumber { get; set; }

        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public double TotalDistanceKm { get; set; }
        public decimal TotalEarned { get; set; }
    }

    public class AdminTablesViewModel
    {
        public IEnumerable<User> Users { get; set; }
        public IEnumerable<UserLevel> UserLevels { get; set; }

        public IEnumerable<DriverProfile> Drivers { get; set; }
        public IEnumerable<DriverLevel> DriverLevels { get; set; }

        public IEnumerable<Vehicle> Vehicles { get; set; }
        public IEnumerable<VehicleType> VehicleTypes { get; set; }

        public IEnumerable<Client> Clients { get; set; }
        public IEnumerable<DiscountProgram> Discounts { get; set; }

        public IEnumerable<Address> Addresses { get; set; }
        public IEnumerable<Order> Orders { get; set; }
        public IEnumerable<Payment> Payments { get; set; }
        public IEnumerable<Feedback> Feedbacks { get; set; }
        public IEnumerable<SystemLog> Logs { get; set; }
    }


}
