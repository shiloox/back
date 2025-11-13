using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Accommodations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration;

public class AccommodationConfiguration : IEntityTypeConfiguration<Accommodation>
{
    public void Configure(EntityTypeBuilder<Accommodation> builder)
    {
        builder.ToTable("accommodations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.HostId)
            .IsRequired();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Location)
            .HasMaxLength(255);

        builder.Property(x => x.BasePrice)
            .HasColumnType("decimal(10,2)");

        builder.Property(x => x.ImageUrl)
            .HasMaxLength(255);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasOne(x => x.AccommodationType)
            .WithMany()
            .HasForeignKey(x => x.AccommodationTypeId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_accommodations_type");

        builder.HasOne(x => x.AccommodationSubType)
            .WithMany()
            .HasForeignKey(x => x.AccommodationSubTypeId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_accommodations_sub_type");
    }
}
