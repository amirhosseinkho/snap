using Microsoft.EntityFrameworkCore;
using RideShare.Api.Domain.Entities;
using RideShare.Api.Domain.Enums;

namespace RideShare.Api.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<RiderProfile> RiderProfiles => Set<RiderProfile>();
    public DbSet<DriverProfile> DriverProfiles => Set<DriverProfile>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<DriverLocation> DriverLocations => Set<DriverLocation>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<TripWaypoint> TripWaypoints => Set<TripWaypoint>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<PromoCode> PromoCodes => Set<PromoCode>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Users
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(x => x.UserId);
            e.Property(x => x.Email).IsRequired().HasMaxLength(256);
            e.Property(x => x.Phone).IsRequired().HasMaxLength(32);
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.Phone).IsUnique();
            e.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            e.HasOne(x => x.RiderProfile)
                .WithOne(x => x.User)
                .HasForeignKey<RiderProfile>(x => x.RiderId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.DriverProfile)
                .WithOne(x => x.User)
                .HasForeignKey<DriverProfile>(x => x.DriverId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Wallet)
                .WithOne(x => x.User)
                .HasForeignKey<Wallet>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // RiderProfile
        modelBuilder.Entity<RiderProfile>(e =>
        {
            e.HasKey(x => x.RiderId);
        });

        // DriverProfile
        modelBuilder.Entity<DriverProfile>(e =>
        {
            e.HasKey(x => x.DriverId);
            e.Property(x => x.NationalId).HasMaxLength(64);
            e.Property(x => x.LicenseNumber).HasMaxLength(64);

            e.HasOne(x => x.CurrentVehicle)
                .WithMany()
                .HasForeignKey(x => x.CurrentVehicleId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // DriverLocation
        modelBuilder.Entity<DriverLocation>(e =>
        {
            e.HasKey(x => x.DriverId);
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.HasOne(x => x.Driver)
                .WithOne(x => x.Location)
                .HasForeignKey<DriverLocation>(x => x.DriverId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.UpdatedAt);
        });

        // Vehicle
        modelBuilder.Entity<Vehicle>(e =>
        {
            e.HasKey(x => x.VehicleId);
            e.Property(x => x.PlateNumber).HasMaxLength(32);
            e.HasIndex(x => x.PlateNumber).IsUnique();
            e.HasOne(x => x.Driver)
                .WithMany(d => d.Vehicles)
                .HasForeignKey(x => x.DriverId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Trip
        modelBuilder.Entity<Trip>(e =>
        {
            e.HasKey(x => x.TripId);
            e.HasIndex(x => new { x.RiderId, x.RequestedAt });
            e.HasIndex(x => new { x.DriverId, x.Status });
            e.Property(x => x.EstimatedPrice).HasColumnType("decimal(18,2)");
            e.Property(x => x.FinalPrice).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.Rider).WithMany().HasForeignKey(x => x.RiderId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Driver).WithMany().HasForeignKey(x => x.DriverId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.PromoCode).WithMany().HasForeignKey(x => x.PromoCodeId).OnDelete(DeleteBehavior.SetNull);
        });

        // TripWaypoint
        modelBuilder.Entity<TripWaypoint>(e =>
        {
            e.HasKey(x => x.TripWaypointId);
            e.HasIndex(x => new { x.TripId, x.Seq }).IsUnique();
            e.HasOne(x => x.Trip).WithMany(t => t.Waypoints).HasForeignKey(x => x.TripId);
        });

        // Payment
        modelBuilder.Entity<Payment>(e =>
        {
            e.HasKey(x => x.PaymentId);
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            e.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.HasOne(x => x.Trip).WithOne(t => t.Payment).HasForeignKey<Payment>(x => x.TripId).OnDelete(DeleteBehavior.Cascade);
        });

        // Wallet
        modelBuilder.Entity<Wallet>(e =>
        {
            e.HasKey(x => x.WalletId);
            e.HasIndex(x => x.UserId).IsUnique();
            e.Property(x => x.Balance).HasColumnType("decimal(18,2)");
        });

        // WalletTransaction
        modelBuilder.Entity<WalletTransaction>(e =>
        {
            e.HasKey(x => x.WalletTransactionId);
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            e.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.HasOne(x => x.Wallet).WithMany(w => w.Transactions).HasForeignKey(x => x.WalletId);
            e.HasIndex(x => new { x.WalletId, x.CreatedAt });
        });

        // Rating
        modelBuilder.Entity<Rating>(e =>
        {
            e.HasKey(x => x.RatingId);
            e.HasOne(x => x.Trip).WithMany().HasForeignKey(x => x.TripId);
            e.Property(x => x.Score).IsRequired();
            e.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.HasIndex(x => new { x.ToUserId, x.CreatedAt });
        });

        // PromoCode
        modelBuilder.Entity<PromoCode>(e =>
        {
            e.HasKey(x => x.PromoCodeId);
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.DiscountValue).HasColumnType("decimal(18,2)");
        });
    }
}
