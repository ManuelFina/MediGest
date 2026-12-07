
using MediGest.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediGest.Web.Data.Configurations;

public class ClinicalRecordConfiguration
    : IEntityTypeConfiguration<ClinicalRecord>
{
    public void Configure(EntityTypeBuilder<ClinicalRecord> builder)
    {
        builder.ToTable("ClinicalRecords");

        builder.HasKey(cr => cr.Id);

        builder.Property(cr => cr.ConsultationReason)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(cr => cr.Symptoms)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(cr => cr.Diagnosis)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(cr => cr.Treatment)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(cr => cr.Observations)
            .HasMaxLength(2000);

        builder.Property(cr => cr.CreatedAt)
            .IsRequired();

        // Un único registro clínico por turno.
        builder.HasIndex(cr => cr.AppointmentId)
            .IsUnique();

        builder.HasOne(cr => cr.Appointment)
            .WithOne()
            .HasForeignKey<ClinicalRecord>(cr => cr.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cr => cr.Patient)
            .WithMany()
            .HasForeignKey(cr => cr.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cr => cr.Professional)
            .WithMany()
            .HasForeignKey(cr => cr.ProfessionalId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
