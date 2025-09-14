using RideShare.Api.Domain.Enums;

namespace RideShare.Api.Domain.Entities;

public class DriverProfile
{
    public Guid DriverId { get; set; } // PK & FK -> Users
    public string NationalId { get; set; } = default!;
    public string LicenseNumber { get; set; } = default!;
    public bool IsOnline { get; set; }
    public double RatingAverage { get; set; }
    public Guid? CurrentVehicleId { get; set; }

    public User User { get; set; } = default!;
    public Vehicle? CurrentVehicle { get; set; }
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    public DriverLocation? Location { get; set; }
}

