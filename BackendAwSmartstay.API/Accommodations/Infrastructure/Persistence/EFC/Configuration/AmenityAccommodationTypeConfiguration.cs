using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration;

public class AmenityAccommodationTypeConfiguration : IEntityTypeConfiguration<AmenityAccommodationType>
{
    public void Configure(EntityTypeBuilder<AmenityAccommodationType> builder)
    {
        builder.ToTable("amenity_accommodation_types");
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Amenity)
            .WithMany()
            .HasForeignKey(x => x.AmenityId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_amenity_type_amenity");

        builder.HasOne(x => x.AccommodationType)
            .WithMany()
            .HasForeignKey(x => x.AccommodationTypeId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_amenity_type_type");

        builder.HasOne(x => x.AccommodationSubType)
            .WithMany()
            .HasForeignKey(x => x.AccommodationSubTypeId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_amenity_type_sub_type");

        builder.HasIndex(x => new { x.AmenityId, x.AccommodationTypeId, x.AccommodationSubTypeId })
            .IsUnique();
    }
}
