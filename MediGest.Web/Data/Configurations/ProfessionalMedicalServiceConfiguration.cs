
using MediGest.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediGest.Web.Data.Configurations;

public class ProfessionalMedicalServiceConfiguration
    : IEntityTypeConfiguration<ProfessionalMedicalService>
{
    public void Configure(
        EntityTypeBuilder<ProfessionalMedicalService> builder)
    {
        builder.HasKey(x => new
        {
            x.ProfessionalId,
            x.MedicalServiceId
        });

        builder.HasOne(x => x.Professional)
            .WithMany(p => p.MedicalServices)
            .HasForeignKey(x => x.ProfessionalId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.MedicalService)
            .WithMany(s => s.Professionals)
            .HasForeignKey(x => x.MedicalServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable("ProfessionalMedicalServices");
    }
}
