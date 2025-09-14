using RideShare.Api.Domain.Enums;

namespace RideShare.Api.Domain.Entities;

public class Payment
{
    public Guid PaymentId { get; set; }
    public Guid TripId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public PaymentStatus Status { get; set; }
    public string Method { get; set; } = "cash"; // cash/card/wallet
    public DateTime CreatedAt { get; set; }

    public Trip Trip { get; set; } = default!;
}

