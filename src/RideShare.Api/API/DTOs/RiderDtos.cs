namespace RideShare.Api.API.DTOs;

public record RequestTripRequest(
    double PickupLat,
    double PickupLng,
    double DropoffLat,
    double DropoffLng,
    string? PickupAddress,
    string? DropoffAddress,
    string? PromoCode
);

