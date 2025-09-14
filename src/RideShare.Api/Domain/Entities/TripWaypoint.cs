namespace RideShare.Api.Domain.Entities;

public class TripWaypoint
{
    public Guid TripWaypointId { get; set; }
    public Guid TripId { get; set; }
    public int Seq { get; set; }
    public double Lat { get; set; }
    public double Lng { get; set; }

    public Trip Trip { get; set; } = default!;
}

