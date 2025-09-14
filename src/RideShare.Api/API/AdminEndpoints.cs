using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RideShare.Api.Infrastructure.Data;

namespace RideShare.Api.API;

public static class AdminEndpoints
{
    private static readonly Dictionary<string, Type> EntityMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["users"] = typeof(Domain.Entities.User),
        ["riderprofiles"] = typeof(Domain.Entities.RiderProfile),
        ["driverprofiles"] = typeof(Domain.Entities.DriverProfile),
        ["vehicles"] = typeof(Domain.Entities.Vehicle),
        ["driverlocations"] = typeof(Domain.Entities.DriverLocation),
        ["trips"] = typeof(Domain.Entities.Trip),
        ["tripwaypoints"] = typeof(Domain.Entities.TripWaypoint),
        ["payments"] = typeof(Domain.Entities.Payment),
        ["wallets"] = typeof(Domain.Entities.Wallet),
        ["wallettransactions"] = typeof(Domain.Entities.WalletTransaction),
        ["ratings"] = typeof(Domain.Entities.Rating),
        ["promocodes"] = typeof(Domain.Entities.PromoCode)
    };

    public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/admin").RequireAuthorization(policy => policy.RequireRole("Admin"));

        g.MapGet("/tables", () => Results.Ok(EntityMap.Keys.OrderBy(k => k)));

        g.MapGet("/schema/{entity}", ([FromServices] AppDbContext db, string entity) =>
        {
            if (!EntityMap.TryGetValue(entity, out var type)) return Results.NotFound();
            var props = type
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && IsSimpleOrNullable(p.PropertyType))
                .Select(p => new {
                    name = p.Name,
                    type = ToSimpleTypeName(p.PropertyType),
                    isKey = p.Name.Equals(type.Name + "Id", StringComparison.OrdinalIgnoreCase) || (p.PropertyType == typeof(Guid) && p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
                });
            return Results.Ok(new { entity, properties = props });
        });

        g.MapGet("/{entity}", async ([FromServices] AppDbContext db, string entity, int page = 1, int pageSize = 50) =>
        {
            if (!EntityMap.TryGetValue(entity, out var type)) return Results.NotFound();
            var q = QuerySet(db, type);
            var total = q.Count();
            var items = q.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return Results.Ok(new { total, page, pageSize, items });
        });

        g.MapPost("/{entity}", async ([FromServices] AppDbContext db, string entity, [FromBody] object body) =>
        {
            if (!EntityMap.TryGetValue(entity, out var type)) return Results.NotFound();
            var json = System.Text.Json.JsonSerializer.Serialize(body);
            var obj = System.Text.Json.JsonSerializer.Deserialize(json, type, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (obj == null) return Results.BadRequest();
            db.Add(obj);
            await db.SaveChangesAsync();
            return Results.Ok(obj);
        });

        g.MapPut("/{entity}/{id}", async ([FromServices] AppDbContext db, string entity, Guid id, [FromBody] object body) =>
        {
            if (!EntityMap.TryGetValue(entity, out var type)) return Results.NotFound();
            var q = QuerySet(db, type);
            var keyProp = FindKeyProperty(type);
            if (keyProp == null) return Results.BadRequest(new { message = "Key not found" });
            var existing = q.FirstOrDefault(x => (Guid)keyProp.GetValue(x)! == id);
            if (existing == null) return Results.NotFound();
            var json = System.Text.Json.JsonSerializer.Serialize(body);
            var updated = System.Text.Json.JsonSerializer.Deserialize(json, type, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (updated == null) return Results.BadRequest();
            // Copy scalar props
            foreach (var p in type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.CanWrite && IsSimple(p.PropertyType)))
            {
                var val = p.GetValue(updated);
                if (p == keyProp) continue; // preserve key
                p.SetValue(existing, val);
            }
            await db.SaveChangesAsync();
            return Results.Ok(existing);
        });

        g.MapDelete("/{entity}/{id}", async ([FromServices] AppDbContext db, string entity, Guid id) =>
        {
            if (!EntityMap.TryGetValue(entity, out var type)) return Results.NotFound();
            var q = QuerySet(db, type);
            var keyProp = FindKeyProperty(type);
            if (keyProp == null) return Results.BadRequest(new { message = "Key not found" });
            var existing = q.FirstOrDefault(x => (Guid)keyProp.GetValue(x)! == id);
            if (existing == null) return Results.NotFound();
            db.Remove(existing);
            await db.SaveChangesAsync();
            return Results.Ok(new { deleted = id });
        });

        return app;
    }

    private static PropertyInfo? FindKeyProperty(Type t)
    {
        // Prefer TypeNameId; fall back to first Guid *Id property
        var preferred = t.GetProperty(t.Name + "Id");
        if (preferred != null) return preferred;
        return t.GetProperties().FirstOrDefault(p => p.PropertyType == typeof(Guid) && p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsSimple(Type t)
    {
        return t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal) || t == typeof(Guid) || t == typeof(DateTime) || t == typeof(double) || t == typeof(float) || t == typeof(bool) || t == typeof(long) || t == typeof(int) || t == typeof(short) || t == typeof(byte) || Nullable.GetUnderlyingType(t) != null && IsSimple(Nullable.GetUnderlyingType(t)!);
    }

    private static bool IsSimpleOrNullable(Type t) => IsSimple(t) || Nullable.GetUnderlyingType(t) != null && IsSimple(Nullable.GetUnderlyingType(t)!);

    private static string ToSimpleTypeName(Type t)
    {
        var u = Nullable.GetUnderlyingType(t) ?? t;
        if (u.IsEnum) return "enum";
        if (u == typeof(string)) return "string";
        if (u == typeof(Guid)) return "guid";
        if (u == typeof(int) || u == typeof(short) || u == typeof(long)) return "int";
        if (u == typeof(decimal) || u == typeof(double) || u == typeof(float)) return "number";
        if (u == typeof(bool)) return "bool";
        if (u == typeof(DateTime)) return "datetime";
        return u.Name.ToLowerInvariant();
    }

    private static IQueryable<object> QuerySet(AppDbContext db, Type type)
    {
        var method = typeof(DbContext).GetMethod("Set", new[] { typeof(Type) });
        if (method == null) throw new InvalidOperationException("DbContext.Set(Type) not found");
        var set = (IQueryable)method.Invoke(db, new object[] { type })!;
        return set.Cast<object>();
    }
}
