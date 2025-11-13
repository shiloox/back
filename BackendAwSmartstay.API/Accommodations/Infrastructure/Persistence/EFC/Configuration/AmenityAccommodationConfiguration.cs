using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration;

public class AmenityAccommodationConfiguration : IEntityTypeConfiguration<AmenityAccommodation>
{
    public void Configure(EntityTypeBuilder<AmenityAccommodation> builder)
    {
        builder.ToTable("amenity_accommodation");
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Amenity)
            .WithMany()
            .HasForeignKey(x => x.AmenityId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_amenity_accommodation_amenity");

        builder.HasOne(x => x.Accommodation)
            .WithMany()
            .HasForeignKey(x => x.AccommodationId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_amenity_accommodation_accommodation");

        builder.HasIndex(x => new { x.AmenityId, x.AccommodationId })
            .IsUnique();
    }
}
