using RideShare.Api.Domain.Enums;

namespace RideShare.Api.Domain.Entities;

public class Vehicle
{
    public Guid VehicleId { get; set; }
    public Guid DriverId { get; set; }
    public string PlateNumber { get; set; } = default!;
    public string Brand { get; set; } = default!;
    public string Model { get; set; } = default!;
    public string Color { get; set; } = default!;
    public VehicleType Type { get; set; }

    public DriverProfile Driver { get; set; } = default!;
}

