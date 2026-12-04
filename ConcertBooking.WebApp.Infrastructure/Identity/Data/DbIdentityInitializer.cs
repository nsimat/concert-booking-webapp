using AutoMapper.Execution;
using ConcertBooking.WebApp.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ConcertBooking.WebApp.Infrastructure.Identity.Data;

internal static class DbIdentityInitializer
{
    internal static async Task SeedIdentityAsync(AppIdentityDbContext context, CancellationToken cancellationToken)
    {
        var hasher = new PasswordHasher<ApplicationUser>();
        
        // 1. Rôles
        var adminRoleId = Guid.Parse("35c30259-3b44-4787-9466-7bbae750a2ce");
        var customerRoleId = Guid.Parse("cfeafd06-4f0e-443f-99ac-e8baeb09efd2");
        var controllerRoleId = Guid.Parse("800b093b-50bd-4e8c-b608-49f6e4b655a4");

        if (!await context.Roles.AnyAsync(cancellationToken))
        {
            context.Roles.AddRange(
                new IdentityRole<Guid> { Id = adminRoleId, Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole<Guid> { Id = customerRoleId, Name = "Customer", NormalizedName = "CUSTOMER" },
                new IdentityRole<Guid> { Id = controllerRoleId, Name = "Controller", NormalizedName = "CONTROLLER" }
            );
            await context.SaveChangesAsync(cancellationToken);
        }
        
        // 2. Utilisateurs et attributions de rôles
        var adminId = Guid.Parse("d1c5f103-d512-4cb1-ac9e-288816027769");
        var testUserId = Guid.Parse("9d513e5a-c9d3-43ee-8d3e-e4595bff39f7");

        if (!await context.Users.AnyAsync(cancellationToken))
        {
            var admin = new ApplicationUser()
            {
                Id = adminId,
                UserName = "Admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@goldenbookevent.art",
                NormalizedEmail = "ADMIN@GOLDENBOOKEVENT.ART",
                EmailConfirmed = true,
                SecurityStamp = Guid.CreateVersion7().ToString()
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin@123!");

            var testUser = new ApplicationUser()
            {
                Id = testUserId,
                UserName = "TestUser",
                NormalizedUserName = "TESTUSER",
                Email = "testuser@goldenbookevent.art",
                NormalizedEmail = "TESTUSER@GOLDENBOOKEVENT.ART",
                EmailConfirmed = true,
                SecurityStamp = Guid.CreateVersion7().ToString()
            };
            testUser.PasswordHash = hasher.HashPassword(testUser, "TestUser@123!");

            context.Users.AddRange(admin, testUser);

            context.UserRoles.AddRange(
                new IdentityUserRole<Guid> { UserId = adminId, RoleId = adminRoleId },
                new IdentityUserRole<Guid> { UserId = testUserId, RoleId = customerRoleId }
            );

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}