
using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Data.Configurations;

public class NotificationConfiguration
    : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications", table =>
        {
            table.HasCheckConstraint(
                "CK_Notifications_NotificationType",
                "[NotificationType] IN ('EmergencyAppointment', 'AppointmentUpdate', 'AppointmentCancellation', 'General')");
        });

        builder.HasKey(n => n.NotificationId);

        builder.Property(n => n.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(n => n.Message)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(n => n.NotificationType)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(n => n.IsRead)
            .HasDefaultValue(false);

        builder.Property(n => n.CreatedAt)
            .HasDefaultValueSql("SYSDATETIME()");

        // A user can receive multiple notifications.
        builder.HasOne(n => n.User)
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // An appointment can have multiple notifications.
        // AppointmentId is optional for general notifications.
        builder.HasOne(n => n.Appointment)
            .WithMany(a => a.Notifications)
            .HasForeignKey(n => n.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // User notification lookup.
        builder.HasIndex(n => new
        {
            n.UserId,
            n.IsRead,
            n.CreatedAt
        })
        .IsDescending(false, false, true)
        .HasDatabaseName("IX_Notifications_User_Read_Date");
    }
}
