using HandMe.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HandMe.Infrastructure.Persistence.Configurations;

public sealed class ListingConfiguration : IEntityTypeConfiguration<Listing>
{
    public void Configure(EntityTypeBuilder<Listing> builder)
    {
        builder.ToTable("listings");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Title)
            .HasMaxLength(Listing.TitleMaxLength)
            .IsRequired();

        builder.Property(l => l.Description)
            .HasMaxLength(Listing.DescriptionMaxLength)
            .IsRequired();

        builder.Property(l => l.Price)
            .HasPrecision(12, 2)
            .IsRequired();

        builder.Property(l => l.Currency)
            .HasMaxLength(Listing.CurrencyLength)
            .IsRequired();

        builder.Property(l => l.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(l => l.CreatedAtUtc)
            .IsRequired();

        builder.Property(l => l.UpdatedAtUtc)
            .IsRequired();

        // PostgreSQL system column used for optimistic concurrency checks.
        builder.Property<uint>("xmin")
            .IsRowVersion();

        builder.HasIndex(l => new { l.Status, l.CreatedAtUtc });
    }
}
