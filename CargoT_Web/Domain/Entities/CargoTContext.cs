using Microsoft.EntityFrameworkCore;

namespace CargoT_Web.Domain.Entities
{
    public class CargoTContext : DbContext
    {
        public CargoTContext(DbContextOptions<CargoTContext> options) : base(options) { }

        public DbSet<UserLevel> UserLevels { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<VehicleType> VehicleTypes { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<DriverLevel> DriverLevels { get; set; }
        public DbSet<DriverProfile> DriverProfiles { get; set; }
        public DbSet<DiscountProgram> DiscountPrograms { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<SystemLog> SystemLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Client>()
                .HasOne(c => c.DiscountProgram)
                .WithMany(dp => dp.Clients)
                .HasForeignKey(c => c.DiscountProgramId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.StartPoint)
                .WithMany()
                .HasForeignKey(o => o.StartPointId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.EndPoint)
                .WithMany()
                .HasForeignKey(o => o.EndPointId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Vehicle>()
                .HasIndex(v => v.PlateNumber)
                .IsUnique();
        }
    }
}
