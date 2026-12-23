using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Data.Configurations;

public class ProviderAvailabilityConfiguration
    : IEntityTypeConfiguration<ProviderAvailability>
{
    public void Configure(EntityTypeBuilder<ProviderAvailability> builder)
    {
        builder.ToTable("ProviderAvailability", table =>
        {
            table.HasCheckConstraint(
                "CK_ProviderAvailability_DayOfWeek",
                "[DayOfWeek] BETWEEN 1 AND 7");

            table.HasCheckConstraint(
                "CK_ProviderAvailability_Time",
                "[StartTime] < [EndTime]");

            table.HasCheckConstraint(
                "CK_ProviderAvailability_SlotDuration",
                "[SlotDurationMinutes] > 0");
        });

        builder.HasKey(a => a.ProviderAvailabilityId);

        builder.Property(a => a.StartTime)
            .HasColumnType("time(0)");

        builder.Property(a => a.EndTime)
            .HasColumnType("time(0)");

        builder.Property(a => a.SlotDurationMinutes)
            .HasDefaultValue((short)30);

        builder.Property(a => a.IsActive)
            .HasDefaultValue(true);

        builder.Property(a => a.CreatedAt)
            .HasDefaultValueSql("SYSDATETIME()");

        builder.HasIndex(a => new
        {
            a.ProviderId,
            a.DayOfWeek
        }).HasDatabaseName("IX_ProviderAvailability_Provider_Day");

        builder.HasIndex(a => new
        {
            a.ProviderId,
            a.DayOfWeek,
            a.StartTime
        }).IsUnique();

        builder.HasOne(a => a.Provider)
            .WithMany(p => p.Availabilities)
            .HasForeignKey(a => a.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}