using RideShare.Api.Domain.Enums;

namespace RideShare.Api.API.DTOs;

public record RegisterRequest(string Email, string Phone, string Password, UserRole Role,
    string? NationalId = null, string? LicenseNumber = null,
    string? VehiclePlate = null, string? VehicleBrand = null, string? VehicleModel = null, string? VehicleColor = null);

public record LoginRequest(string Email, string Password);

