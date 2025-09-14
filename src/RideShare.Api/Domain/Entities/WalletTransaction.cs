using RideShare.Api.Domain.Enums;

namespace RideShare.Api.Domain.Entities;

public class WalletTransaction
{
    public Guid WalletTransactionId { get; set; }
    public Guid WalletId { get; set; }
    public WalletTransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string? Reference { get; set; }
    public DateTime CreatedAt { get; set; }

    public Wallet Wallet { get; set; } = default!;
}

