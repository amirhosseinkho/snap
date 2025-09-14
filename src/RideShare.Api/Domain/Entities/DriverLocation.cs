namespace RideShare.Api.Domain.Entities;

public class DriverLocation
{
    public Guid DriverId { get; set; } // PK & FK -> DriverProfile
    public double Lat { get; set; }
    public double Lng { get; set; }
    public DateTime UpdatedAt { get; set; }

    public DriverProfile Driver { get; set; } = default!;
}

