
using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Data.Configurations;

public class AppointmentAuditConfiguration
    : IEntityTypeConfiguration<AppointmentAudit>
{
    public void Configure(EntityTypeBuilder<AppointmentAudit> builder)
    {
        builder.ToTable("AppointmentAudit", table =>
        {
            table.HasCheckConstraint(
                "CK_AppointmentAudit_Action",
                "[Action] IN ('Created', 'Rescheduled', 'Cancelled', 'StatusChanged')");
        });

        builder.HasKey(a => a.AuditId);

        builder.Property(a => a.Action)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(a => a.OldStatus)
            .HasMaxLength(20);

        builder.Property(a => a.NewStatus)
            .HasMaxLength(20);

        builder.Property(a => a.ChangeReason)
            .HasMaxLength(500);

        builder.Property(a => a.ChangedAt)
            .HasDefaultValueSql("SYSDATETIME()");

        // One appointment can have multiple audit records.
        builder.HasOne(a => a.Appointment)
            .WithMany(a => a.AppointmentAudits)
            .HasForeignKey(a => a.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Track which user made the change.
        builder.HasOne(a => a.ChangedByUser)
            .WithMany()
            .HasForeignKey(a => a.ChangedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
