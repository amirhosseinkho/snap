using Microsoft.Extensions.Configuration;

namespace RideShare.Api.Application.Services;

public class PricingService
{
    private readonly IConfiguration _cfg;
    public PricingService(IConfiguration cfg)
    {
        _cfg = cfg;
    }

    public (double distanceKm, decimal estimatedPrice) Estimate(double pickupLat, double pickupLng, double dropLat, double dropLng)
    {
        var distanceKm = GeoUtils.HaversineKm(pickupLat, pickupLng, dropLat, dropLng);
        var baseFare = _cfg.GetValue<decimal>("Pricing:BaseFare", 1.5m);
        var perKm = _cfg.GetValue<decimal>("Pricing:PerKm", 0.7m);
        var surge = _cfg.GetValue<decimal>("Pricing:SurgeMultiplier", 1.0m);
        var price = (baseFare + (perKm * (decimal)distanceKm)) * surge;
        return (distanceKm, Decimal.Round(price, 2));
    }
}

