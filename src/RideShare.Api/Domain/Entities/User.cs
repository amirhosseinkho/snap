using RideShare.Api.Domain.Enums;

namespace RideShare.Api.Domain.Entities;

public class User
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public byte[] PasswordHash { get; set; } = default!;
    public byte[] PasswordSalt { get; set; } = default!;
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }

    public RiderProfile? RiderProfile { get; set; }
    public DriverProfile? DriverProfile { get; set; }
    public Wallet? Wallet { get; set; }
}

