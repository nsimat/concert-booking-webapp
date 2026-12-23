using System.Security.Claims;
using System.Text;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.BarCode;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.ImageUrl;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Messaging;
using ConcertBooking.WebApp.Infrastructure.Barcode;
using ConcertBooking.WebApp.Infrastructure.Identity.Data;
using ConcertBooking.WebApp.Infrastructure.Identity.Services;
using ConcertBooking.WebApp.Infrastructure.Identity.Entities;
using ConcertBooking.WebApp.Infrastructure.Identity.services;
using ConcertBooking.WebApp.Infrastructure.ImageUrl;
using ConcertBooking.WebApp.Infrastructure.Mail;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;


namespace ConcertBooking.WebApp.Infrastructure.Services;

public static class InfrastructureServicesRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppIdentityDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("ConcertBookingIdentityConnectionString"),
                sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", schema: "Identity"))
                .UseAsyncSeeding(async (context,_, cancellationToken) =>
                {
                    await DbIdentityInitializer.SeedIdentityAsync(
                        (AppIdentityDbContext)context, cancellationToken);
                })
                .UseSeeding((context, _) =>
                {
                    DbIdentityInitializer.SeedIdentityAsync((AppIdentityDbContext)context,
                        CancellationToken.None)
                        .GetAwaiter()
                        .GetResult();
                });
        });

        // 1. Identity configuration
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 8;
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<AppIdentityDbContext>()
        .AddDefaultTokenProviders();

        // 2. Configure JWT authentication
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.MapInboundClaims = false; // Prevent automatic mapping of claims to Microsoft-specific claim types
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ClockSkew = TimeSpan.Zero, // Remove the default 5 minutes of clock skew on token expiration
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidAudience = configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"]!)),
                RoleClaimType = ClaimTypes.Role, // Ensure that the role claim type is set to "role" to match the claims in the JWT
                NameClaimType = ClaimTypes.Name // Ensure that the name claim type is set to "name" to match the claims in the JWT
            };
        });

        // 3. Configure CORS policy to allow HttpOnly cookies from the frontend application
        services.AddCors(options =>
        {
            options.AddPolicy("FrontendPolicy", policy =>
            {
                policy.WithOrigins("http://localhost:4200", "https://localhost:4200") // Replace with your frontend application's URL
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials(); // Allow cookies (also the HttpOnly flag) to be sent with requests
            });
        });

        services.AddSingleton(TimeProvider.System);
        services.AddHttpContextAccessor();
        services.AddScoped<IUtilityService, UtilityService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IJwtProvider, JwtProvider>();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddTransient<IEmailService, EmailService>();
        services.AddScoped<IBarcodeService, BarcodeService>();
        return services;
    }
}
