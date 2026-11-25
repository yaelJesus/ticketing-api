using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Domain.Entities;

namespace Ticketing.Infrastructure.Persistence.Configurations
{
    public class SeatConfiguration : IEntityTypeConfiguration<Seat>
    {
        public void Configure(EntityTypeBuilder<Seat> builder)
        {
            builder.ToTable("Seats");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedNever();

            builder.Property(s => s.Row).IsRequired().HasMaxLength(10);
            builder.Property(s => s.Number).IsRequired();
            builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);

            builder.HasIndex(s => new { s.ZoneId, s.Row, s.Number }).IsUnique().HasFilter("[IsActive] = 1");

            builder.HasQueryFilter(s => s.IsActive);
        }
    }
}
