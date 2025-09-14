using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RideShare.Api.API.DTOs;
using RideShare.Api.Application.Services;
using RideShare.Api.Domain.Entities;
using RideShare.Api.Domain.Enums;
using RideShare.Api.Infrastructure.Data;

namespace RideShare.Api.API;

public static class RiderEndpoints
{
    public static IEndpointRouteBuilder MapRiderEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/rider").RequireAuthorization(policy => policy.RequireRole("Rider"));

        g.MapGet("/trips", async ([FromServices] AppDbContext db, ClaimsPrincipal user) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var trips = await db.Trips.Where(t => t.RiderId == userId)
                .OrderByDescending(t => t.RequestedAt)
                .Take(50)
                .ToListAsync();
            return Results.Ok(trips);
        });

        g.MapPost("/request-trip", async (
            [FromServices] AppDbContext db,
            [FromServices] PricingService pricing,
            [FromServices] MatchingService matching,
            ClaimsPrincipal user,
            [FromBody] RequestTripRequest req) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var (dist, price) = pricing.Estimate(req.PickupLat, req.PickupLng, req.DropoffLat, req.DropoffLng);

            // Create trip
            var trip = new Trip
            {
                TripId = Guid.NewGuid(),
                RiderId = userId,
                Status = TripStatus.Requested,
                PickupLat = req.PickupLat,
                PickupLng = req.PickupLng,
                PickupAddress = req.PickupAddress,
                DropoffLat = req.DropoffLat,
                DropoffLng = req.DropoffLng,
                DropoffAddress = req.DropoffAddress,
                DistanceKm = dist,
                EstimatedPrice = price,
                RequestedAt = DateTime.UtcNow
            };

            // Apply promo if valid
            if (!string.IsNullOrWhiteSpace(req.PromoCode))
            {
                var code = await db.PromoCodes.FirstOrDefaultAsync(p => p.Code == req.PromoCode && (p.ExpiresAt == null || p.ExpiresAt > DateTime.UtcNow));
                if (code != null)
                {
                    trip.PromoCodeId = code.PromoCodeId;
                    // simple client-side reflection in pricing UI; final will be applied at payment
                }
            }

            db.Trips.Add(trip);
            await db.SaveChangesAsync();

            // Try match a driver
            var driver = await matching.FindNearestAvailableDriverAsync(req.PickupLat, req.PickupLng);
            if (driver != null)
            {
                trip.DriverId = driver.UserId;
                trip.Status = TripStatus.Assigned;
                trip.AssignedAt = DateTime.UtcNow;
                await db.SaveChangesAsync();
            }

            return Results.Ok(trip);
        });

        g.MapPost("/cancel-trip/{tripId:guid}", async ([FromServices] AppDbContext db, ClaimsPrincipal user, Guid tripId) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var trip = await db.Trips.FirstOrDefaultAsync(t => t.TripId == tripId && t.RiderId == userId);
            if (trip == null) return Results.NotFound();
            if (trip.Status is TripStatus.Started or TripStatus.Completed)
                return Results.BadRequest(new { message = "Cannot cancel after trip started" });
            trip.Status = TripStatus.Canceled;
            trip.CanceledAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            return Results.Ok(trip);
        });

        return app;
    }
}

