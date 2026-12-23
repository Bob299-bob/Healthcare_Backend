
using Healthcare.Domain.Entities;
using Healthcare.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Data.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        // Table configuration
        builder.ToTable("Appointments", table =>
        {
            table.HasCheckConstraint(
                "CK_Appointments_AppointmentType",
                "\"AppointmentType\" IN ('Regular', 'Emergency')");

            table.HasCheckConstraint(
                "CK_Appointments_BookingSource",
                "\"BookingSource\" IN ('Patient', 'ClinicalStaff')");

            table.HasCheckConstraint(
                "CK_Appointments_Status",
                "\"Status\" IN ('Scheduled', 'Completed', 'Cancelled')");

            table.HasCheckConstraint(
                "CK_Appointments_DateRange",
                "\"AppointmentDateTime\" < \"AppointmentEndDateTime\"");
        });

        // Primary Key
        builder.HasKey(a => a.AppointmentId);

        // Store enums as strings
        builder.Property(a => a.AppointmentType)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(a => a.BookingSource)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue(AppointmentStatus.Scheduled)
            .HasSentinel((AppointmentStatus)(-1));

        // Appointment details
        builder.Property(a => a.ReasonForVisit)
            .HasMaxLength(500);

        builder.Property(a => a.CancellationReason)
            .HasMaxLength(500);

        builder.Property(a => a.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Composite alternate key
        builder.HasAlternateKey(a => new
        {
            a.AppointmentId,
            a.PatientId,
            a.ProviderId
        });

        // Provider appointment lookup
        builder.HasIndex(a => new
        {
            a.ProviderId,
            a.AppointmentDateTime
        })
        .HasDatabaseName("IX_Appointments_Provider_Date");

        // Patient appointment lookup
        builder.HasIndex(a => new
        {
            a.PatientId,
            a.AppointmentDateTime
        })
        .HasDatabaseName("IX_Appointments_Patient_Date");

        // Patient relationship
        builder.HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Provider relationship
        builder.HasOne(a => a.Provider)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);

        // User who created the appointment
        builder.HasOne(a => a.CreatedByUser)
            .WithMany()
            .HasForeignKey(a => a.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
