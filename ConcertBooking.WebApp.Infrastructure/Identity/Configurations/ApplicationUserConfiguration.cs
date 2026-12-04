using ConcertBooking.WebApp.Infrastructure.Identity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConcertBooking.WebApp.Infrastructure.Identity.Configurations;

internal class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> entity)
    {
        entity.ToTable("ApplicationUser");
        
        entity.Property(u => u.RefreshToken)
            .HasMaxLength(1024);
        entity.Property(u => u.RefreshTokenExpiryTime)
            .HasColumnType("datetimeoffset");
    }
}