
using MediGest.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediGest.Web.Data.Configurations;

public class MedicalPrescriptionItemConfiguration
    : IEntityTypeConfiguration<MedicalPrescriptionItem>
{
    public void Configure(EntityTypeBuilder<MedicalPrescriptionItem> builder)
    {
        builder.HasKey(pi => pi.Id);

        builder.Property(pi => pi.Medication)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(pi => pi.Presentation)
            .HasMaxLength(200);

        builder.Property(pi => pi.Dosage)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(pi => pi.Frequency)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(pi => pi.Duration)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(pi => pi.Instructions)
            .HasMaxLength(1000);
    }
}
