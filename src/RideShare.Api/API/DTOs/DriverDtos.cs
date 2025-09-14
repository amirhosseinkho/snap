namespace RideShare.Api.API.DTOs;

public record DriverOnlineRequest(bool Online);
public record UpdateLocationRequest(double Lat, double Lng);
public record CompleteTripRequest(string Method);

