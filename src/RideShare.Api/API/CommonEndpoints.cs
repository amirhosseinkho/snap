using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RideShare.Api.Infrastructure.Data;

namespace RideShare.Api.API;

public static class CommonEndpoints
{
    public static IEndpointRouteBuilder MapCommonEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api").RequireAuthorization();

        g.MapGet("/trips/{tripId:guid}", async ([FromServices] AppDbContext db, ClaimsPrincipal user, Guid tripId) =>
        {
            var id = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var trip = await db.Trips.FirstOrDefaultAsync(t => t.TripId == tripId && (t.RiderId == id || t.DriverId == id));
            if (trip == null) return Results.NotFound();
            return Results.Ok(trip);
        });

        return app;
    }
}
