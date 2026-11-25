using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Domain.Entities;

namespace Ticketing.Infrastructure.Persistence.Configurations
{
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.ToTable("Events");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedNever();

            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.Property(e => e.StartAt).IsRequired();
            builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);

            builder.HasMany(e => e.Zones)
                   .WithOne()
                   .HasForeignKey(z => z.Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Navigation(e => e.Zones).UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasQueryFilter(e => e.IsActive);
        }
    }
}
