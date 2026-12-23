
using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Data.Configurations;

public class EncounterConfiguration : IEntityTypeConfiguration<Encounter>
{
    public void Configure(EntityTypeBuilder<Encounter> builder)
    {
        builder.ToTable("Encounters", table =>
        {
            table.HasCheckConstraint(
                "CK_Encounters_Status",
                "[Status] IN ('InProgress', 'Completed')");
        });

        builder.HasKey(e => e.EncounterId);

        builder.Property(e => e.EncounterDate)
            .HasDefaultValueSql("SYSDATETIME()");

        builder.Property(e => e.Symptoms)
            .HasColumnType("varchar(max)");

        builder.Property(e => e.Diagnosis)
            .HasColumnType("varchar(max)");

        builder.Property(e => e.ClinicalNotes)
            .HasColumnType("varchar(max)");

        builder.Property(e => e.TreatmentPlan)
            .HasColumnType("varchar(max)");

        builder.Property(e => e.Status)
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("InProgress");

        builder.Property(e => e.CreatedAt)
            .HasDefaultValueSql("SYSDATETIME()");

        // One appointment can have only one encounter.
        builder.HasIndex(e => e.AppointmentId)
            .IsUnique();

        // Patient encounter history lookup.
        builder.HasIndex(e => new
        {
            e.PatientId,
            e.EncounterDate
        })
        .HasDatabaseName("IX_Encounters_Patient_Date");

        // Ensure appointment, patient and provider all match.
        builder.HasOne(e => e.Appointment)
            .WithOne(a => a.Encounter)
            .HasForeignKey<Encounter>(e => new
            {
                e.AppointmentId,
                e.PatientId,
                e.ProviderId
            })
            .HasPrincipalKey<Appointment>(a => new
            {
                a.AppointmentId,
                a.PatientId,
                a.ProviderId
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Patient)
            .WithMany(p => p.Encounters)
            .HasForeignKey(e => e.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Provider)
            .WithMany(p => p.Encounters)
            .HasForeignKey(e => e.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
