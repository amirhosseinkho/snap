using Microsoft.EntityFrameworkCore;
using RideShare.Api.Domain.Entities;

namespace RideShare.Api.Application.Services;

public class MatchingService
{
    private readonly Infrastructure.Data.AppDbContext _db;
    public MatchingService(Infrastructure.Data.AppDbContext db)
    {
        _db = db;
    }

    public async Task<User?> FindNearestAvailableDriverAsync(double pickupLat, double pickupLng, double radiusKm = 5)
    {
        // If database provider is SQL Server and spatial proc exists, try server-side nearest.
        var provider = _db.Database.ProviderName ?? string.Empty;
        if (provider.Contains("SqlServer", StringComparison.OrdinalIgnoreCase))
        {
            var userId = await FindNearestDriverSqlServerAsync(pickupLat, pickupLng, radiusKm);
            if (userId != null)
            {
                return await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId.Value);
            }
        }

        var candidates = await _db.DriverProfiles
            .Include(d => d.User)
            .Include(d => d.Location)
            .Where(d => d.IsOnline && d.Location != null)
            .ToListAsync();

        User? best = null;
        double bestDist = double.MaxValue;
        foreach (var d in candidates)
        {
            var dist = GeoUtils.HaversineKm(pickupLat, pickupLng, d.Location!.Lat, d.Location.Lng);
            if (dist < bestDist && dist <= radiusKm)
            {
                bestDist = dist;
                best = d.User;
            }
        }
        return best;
    }

    private async Task<Guid?> FindNearestDriverSqlServerAsync(double pickupLat, double pickupLng, double radiusKm)
    {
        try
        {
            await using var conn = _db.Database.GetDbConnection();
            if (conn.State != System.Data.ConnectionState.Open) await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "dbo.sp_FindNearestOnlineDriver";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            var p1 = cmd.CreateParameter(); p1.ParameterName = "@PickupLat"; p1.Value = pickupLat; cmd.Parameters.Add(p1);
            var p2 = cmd.CreateParameter(); p2.ParameterName = "@PickupLng"; p2.Value = pickupLng; cmd.Parameters.Add(p2);
            var p3 = cmd.CreateParameter(); p3.ParameterName = "@RadiusKm"; p3.Value = radiusKm; cmd.Parameters.Add(p3);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var ordinal = reader.GetOrdinal("UserId");
                return reader.GetGuid(ordinal);
            }
        }
        catch
        {
            // Stored proc might be missing; ignore and fallback.
        }
        return null;
    }
}
