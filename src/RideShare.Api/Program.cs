using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RideShare.Api.Application.Services;
using RideShare.Api.Infrastructure.Data;
using RideShare.Api.API;

var builder = WebApplication.CreateBuilder(args);

// DbContext (SQLite for local)
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Auth - JWT
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = Encoding.UTF8.GetBytes(jwtSection["Secret"]!);
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(jwtKey),
            ClockSkew = TimeSpan.FromMinutes(2)
        };
    });

builder.Services.AddAuthorization();

// Services
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<PricingService>();
builder.Services.AddScoped<MatchingService>();
builder.Services.AddScoped<PaymentService>();

// Controllers/Endpoints & Static files
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddRouting();

var app = builder.Build();

// Initialize database and seed essentials
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    await RideShare.Api.Infrastructure.Data.DbInitializer.SeedAsync(db, scope.ServiceProvider.GetRequiredService<AuthService>(), builder.Configuration);
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

// Swagger UI
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "RideShare API v1");
    c.RoutePrefix = "swagger";
});

// Map endpoints
app.MapAuthEndpoints();
app.MapRiderEndpoints();
app.MapDriverEndpoints();
app.MapAdminEndpoints();
app.MapCommonEndpoints();

// Health
app.MapGet("/api/health", () => new { ok = true, ts = DateTimeOffset.UtcNow });

app.Run();
