namespace CargoT_Web.Models
{
    public class OrderDto
    {
        public string? OrderNumber { get; set; }
        public int ClientId { get; set; }
        public int StartPointId { get; set; }
        public int EndPointId { get; set; }
        public decimal WeightKg { get; set; }
        public decimal VolumeM3 { get; set; }
        public decimal Price { get; set; }
        public decimal? FinalPrice { get; set; }
    }

    public class OrderPriceRequest
    {
        public int ClientId { get; set; }
        public int StartPointId { get; set; }
        public int EndPointId { get; set; }
        public double WeightKg { get; set; } = 0;
        public double VolumeM3 { get; set; } = 0;
    }

    public class VehicleDto
    {
        public int? Id { get; set; }
        public string Model { get; set; }
        public string PlateNumber { get; set; }
        public int VehicleTypeId { get; set; }
        public string VehicleTypeName { get; set; }
        public int? AssignedDriverId { get; set; }
        public string AssignedDriverName { get; set; }
    }

    public class AddressDto
    {
        public int Id { get; set; }
        public string Country { get; set; }
        public string Region { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string PostalCode { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }

    public class ClientDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string CompanyName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int? DiscountProgramId { get; set; }
        public string DiscountProgramName { get; set; }
        public decimal? DiscountPercent { get; set; }
    }


}
