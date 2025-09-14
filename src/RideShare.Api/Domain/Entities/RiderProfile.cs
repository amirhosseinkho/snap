namespace RideShare.Api.Domain.Entities;

public class RiderProfile
{
    public Guid RiderId { get; set; } // PK & FK -> Users
    public string? DefaultPaymentMethod { get; set; }
    public double RatingAverage { get; set; }

    public User User { get; set; } = default!;
}

