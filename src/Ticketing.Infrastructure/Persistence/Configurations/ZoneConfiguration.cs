using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Domain.Entities;

namespace Ticketing.Infrastructure.Persistence.Configurations
{
    public class ZoneConfiguration : IEntityTypeConfiguration<Zone>
    {
        public void Configure(EntityTypeBuilder<Zone> builder)
        {
            builder.ToTable("Zones");
            builder.HasKey(z => z.Id);
            builder.Property(z => z.Id).ValueGeneratedNever();

            builder.Property(z => z.Name).IsRequired().HasMaxLength(100);
            builder.Property(z => z.Price).IsRequired().HasPrecision(18, 2);
            builder.Property(z => z.Capacity).IsRequired();

            builder.HasMany(z => z.Seats)
                   .WithOne()
                   .HasForeignKey(s => s.ZoneId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(z => new { z.Id, z.Name }).IsUnique().HasFilter("[IsActive] = 1");

            builder.Navigation(z => z.Seats).UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasQueryFilter(z => z.IsActive);
        }
    }
}
