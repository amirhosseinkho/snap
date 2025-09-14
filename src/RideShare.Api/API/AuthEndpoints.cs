using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using RideShare.Api.API.DTOs;
using RideShare.Api.Application.Services;
using RideShare.Api.Domain.Entities;
using RideShare.Api.Domain.Enums;
using RideShare.Api.Infrastructure.Data;

namespace RideShare.Api.API;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/auth");

        g.MapPost("/register", async ([FromServices] AppDbContext db, [FromServices] AuthService auth, [FromBody] RegisterRequest req) =>
        {
            if (await db.Users.AnyAsync(u => u.Email == req.Email))
                return Results.BadRequest(new { message = "Email already registered" });
            var (hash, salt) = auth.HashPassword(req.Password);
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = req.Email,
                Phone = req.Phone,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = req.Role,
                CreatedAt = DateTime.UtcNow
            };
            db.Users.Add(user);

            if (req.Role == UserRole.Rider)
            {
                db.RiderProfiles.Add(new RiderProfile { RiderId = user.UserId, RatingAverage = 5.0 });
            }
            else if (req.Role == UserRole.Driver)
            {
                if (string.IsNullOrWhiteSpace(req.NationalId) || string.IsNullOrWhiteSpace(req.LicenseNumber))
                    return Results.BadRequest(new { message = "Driver requires NationalId and LicenseNumber" });
                var dp = new DriverProfile
                {
                    DriverId = user.UserId,
                    NationalId = req.NationalId!,
                    LicenseNumber = req.LicenseNumber!,
                    IsOnline = false,
                    RatingAverage = 5.0
                };
                db.DriverProfiles.Add(dp);
                if (!string.IsNullOrWhiteSpace(req.VehiclePlate))
                {
                    var v = new Vehicle
                    {
                        VehicleId = Guid.NewGuid(),
                        DriverId = dp.DriverId,
                        PlateNumber = req.VehiclePlate!,
                        Brand = req.VehicleBrand ?? "",
                        Model = req.VehicleModel ?? "",
                        Color = req.VehicleColor ?? "",
                        Type = Domain.Enums.VehicleType.Standard
                    };
                    db.Vehicles.Add(v);
                    dp.CurrentVehicleId = v.VehicleId;
                }
                db.DriverLocations.Add(new DriverLocation { DriverId = dp.DriverId, Lat = 0, Lng = 0, UpdatedAt = DateTime.UtcNow });
            }

            db.Wallets.Add(new Wallet { WalletId = Guid.NewGuid(), User = user, Balance = 0 });
            await db.SaveChangesAsync();
            return Results.Ok(new { message = "Registered", userId = user.UserId });
        });

        g.MapPost("/login", async ([FromServices] AppDbContext db, [FromServices] AuthService auth, [FromBody] LoginRequest req) =>
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user == null) return Results.Unauthorized();
            if (!auth.VerifyPassword(req.Password, user.PasswordHash, user.PasswordSalt)) return Results.Unauthorized();
            user.LastLoginAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            var token = auth.IssueJwt(user);
            return Results.Ok(new { token, role = user.Role.ToString(), userId = user.UserId });
        });

        g.MapGet("/me", [Authorize] async ([FromServices] AppDbContext db, ClaimsPrincipal user) =>
        {
            var id = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var u = await db.Users.AsNoTracking().FirstAsync(x => x.UserId == id);
            return Results.Ok(new { u.UserId, u.Email, u.Phone, role = u.Role.ToString() });
        });

        return app;
    }
}
