using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RideShare.Api.API.DTOs;
using RideShare.Api.Application.Services;
using RideShare.Api.Domain.Enums;
using RideShare.Api.Infrastructure.Data;

namespace RideShare.Api.API;

public static class DriverEndpoints
{
    public static IEndpointRouteBuilder MapDriverEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/driver").RequireAuthorization(policy => policy.RequireRole("Driver"));

        g.MapPost("/online", async ([FromServices] AppDbContext db, ClaimsPrincipal user, [FromBody] DriverOnlineRequest req) =>
        {
            var id = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var driver = await db.DriverProfiles.Include(d => d.Location).FirstAsync(d => d.DriverId == id);
            driver.IsOnline = req.Online;
            if (driver.Location == null)
            {
                db.DriverLocations.Add(new Domain.Entities.DriverLocation
                {
                    DriverId = driver.DriverId,
                    Lat = 0,
                    Lng = 0,
                    UpdatedAt = DateTime.UtcNow
                });
            }
            await db.SaveChangesAsync();
            return Results.Ok(new { online = driver.IsOnline });
        });

        g.MapPost("/location", async ([FromServices] AppDbContext db, ClaimsPrincipal user, [FromBody] UpdateLocationRequest req) =>
        {
            var id = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var loc = await db.DriverLocations.FirstOrDefaultAsync(l => l.DriverId == id);
            if (loc == null)
            {
                loc = new Domain.Entities.DriverLocation { DriverId = id };
                db.DriverLocations.Add(loc);
            }
            loc.Lat = req.Lat; loc.Lng = req.Lng; loc.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            return Results.Ok(new { ok = true });
        });

        g.MapGet("/assigned-trips", async ([FromServices] AppDbContext db, ClaimsPrincipal user) =>
        {
            var id = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var trips = await db.Trips.Where(t => t.DriverId == id && (t.Status == TripStatus.Assigned || t.Status == TripStatus.Accepted))
                .OrderBy(t => t.RequestedAt).ToListAsync();
            return Results.Ok(trips);
        });

        g.MapPost("/accept/{tripId:guid}", async ([FromServices] AppDbContext db, ClaimsPrincipal user, Guid tripId) =>
        {
            var id = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var trip = await db.Trips.FirstOrDefaultAsync(t => t.TripId == tripId && t.DriverId == id);
            if (trip == null) return Results.NotFound();
            if (trip.Status != TripStatus.Assigned) return Results.BadRequest(new { message = "Trip not assignable" });
            trip.Status = TripStatus.Accepted;
            trip.AcceptedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            return Results.Ok(trip);
        });

        g.MapPost("/start/{tripId:guid}", async ([FromServices] AppDbContext db, ClaimsPrincipal user, Guid tripId) =>
        {
            var id = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var trip = await db.Trips.FirstOrDefaultAsync(t => t.TripId == tripId && t.DriverId == id);
            if (trip == null) return Results.NotFound();
            if (trip.Status != TripStatus.Accepted) return Results.BadRequest(new { message = "Trip not in accepted state" });
            trip.Status = TripStatus.Started;
            trip.StartedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            return Results.Ok(trip);
        });

        g.MapPost("/complete/{tripId:guid}", async (
            [FromServices] AppDbContext db,
            [FromServices] PaymentService payments,
            ClaimsPrincipal user, Guid tripId, [FromBody] CompleteTripRequest body) =>
        {
            var id = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var trip = await db.Trips.FirstOrDefaultAsync(t => t.TripId == tripId && t.DriverId == id);
            if (trip == null) return Results.NotFound();
            if (trip.Status != TripStatus.Started) return Results.BadRequest(new { message = "Trip not started" });
            trip.Status = TripStatus.Completed;
            trip.CompletedAt = DateTime.UtcNow;
            trip.FinalPrice = trip.EstimatedPrice;
            await db.SaveChangesAsync();
            await payments.RecordPaymentAsync(trip.TripId, trip.FinalPrice ?? trip.EstimatedPrice, "USD", body.Method);
            return Results.Ok(trip);
        });

        return app;
    }
}

