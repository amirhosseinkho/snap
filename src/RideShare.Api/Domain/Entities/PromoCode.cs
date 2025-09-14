using RideShare.Api.Domain.Enums;

namespace RideShare.Api.Domain.Entities;

public class PromoCode
{
    public Guid PromoCodeId { get; set; }
    public string Code { get; set; } = default!;
    public DiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public int? MaxUses { get; set; }
    public int Uses { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

