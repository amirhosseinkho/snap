using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RideShare.Api.Application.Services;
using RideShare.Api.Domain.Entities;
using RideShare.Api.Domain.Enums;

namespace RideShare.Api.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db, AuthService auth, IConfiguration cfg)
    {
        // Admin user
        if (!await db.Users.AnyAsync(u => u.Role == UserRole.Admin))
        {
            var (hash, salt) = auth.HashPassword("Admin@123");
            var admin = new User
            {
                UserId = Guid.NewGuid(),
                Email = "admin@example.com",
                Phone = "+1000000000",
                Role = UserRole.Admin,
                PasswordHash = hash,
                PasswordSalt = salt,
                CreatedAt = DateTime.UtcNow
            };
            db.Users.Add(admin);
            db.Wallets.Add(new Wallet { WalletId = Guid.NewGuid(), User = admin, Balance = 0 });
            await db.SaveChangesAsync();
        }

        // Default pricing seed via appsettings.Pricing; not stored in DB here.
    }
}

