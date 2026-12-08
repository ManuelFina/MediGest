
using MediGest.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediGest.Web.Data.Configurations;

public class MedicalDocumentConfiguration
    : IEntityTypeConfiguration<MedicalDocument>
{
    public void Configure(EntityTypeBuilder<MedicalDocument> builder)
    {
        builder.HasKey(md => md.Id);

        builder.Property(md => md.DocumentType)
            .IsRequired();

        builder.Property(md => md.Content)
            .HasMaxLength(2000);

        builder.Property(md => md.CreatedAt)
            .IsRequired();

        builder.HasOne(md => md.ClinicalRecord)
            .WithMany()
            .HasForeignKey(md => md.ClinicalRecordId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(md => md.PrescriptionItems)
            .WithOne(pi => pi.MedicalDocument)
            .HasForeignKey(pi => pi.MedicalDocumentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
