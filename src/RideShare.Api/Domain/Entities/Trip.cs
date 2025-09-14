using RideShare.Api.Domain.Enums;

namespace RideShare.Api.Domain.Entities;

public class Trip
{
    public Guid TripId { get; set; }
    public Guid RiderId { get; set; }
    public Guid? DriverId { get; set; }

    public TripStatus Status { get; set; }

    public double PickupLat { get; set; }
    public double PickupLng { get; set; }
    public string? PickupAddress { get; set; }

    public double DropoffLat { get; set; }
    public double DropoffLng { get; set; }
    public string? DropoffAddress { get; set; }

    public double DistanceKm { get; set; }
    public decimal EstimatedPrice { get; set; }
    public decimal? FinalPrice { get; set; }

    public DateTime RequestedAt { get; set; }
    public DateTime? AssignedAt { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CanceledAt { get; set; }

    public Guid? PromoCodeId { get; set; }

    public User Rider { get; set; } = default!;
    public User? Driver { get; set; }
    public Payment? Payment { get; set; }
    public PromoCode? PromoCode { get; set; }
    public ICollection<TripWaypoint> Waypoints { get; set; } = new List<TripWaypoint>();
}

