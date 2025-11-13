using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration;

public class AccommodationSubTypeConfiguration : IEntityTypeConfiguration<AccommodationSubType>
{
    public void Configure(EntityTypeBuilder<AccommodationSubType> builder)
    {
        builder.ToTable("accommodation_sub_types");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(50);
        builder.HasIndex(x => x.Code).IsUnique();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .HasMaxLength(4000);

        builder.HasOne(x => x.AccommodationType)
            .WithMany(x => x.SubTypes)
            .HasForeignKey(x => x.AccommodationTypeId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_accommodation_sub_types_type");
    }
}
