using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Data.Configurations;

public class ProviderTimeOffConfiguration
    : IEntityTypeConfiguration<ProviderTimeOff>
{
    public void Configure(EntityTypeBuilder<ProviderTimeOff> builder)
    {
        builder.ToTable("ProviderTimeOff", table =>
        {
            table.HasCheckConstraint(
                "CK_ProviderTimeOff_DateRange",
                "[StartDateTime] < [EndDateTime]");
        });

        builder.HasKey(t => t.ProviderTimeOffId);

        builder.Property(t => t.Reason)
            .HasMaxLength(500);

        builder.Property(t => t.IsApproved)
            .HasDefaultValue(false);

        builder.Property(t => t.CreatedAt)
            .HasDefaultValueSql("SYSDATETIME()");

        builder.HasIndex(t => new
        {
            t.ProviderId,
            t.StartDateTime,
            t.EndDateTime
        }).HasDatabaseName("IX_ProviderTimeOff_Provider_Date");

        builder.HasOne(t => t.Provider)
            .WithMany(p => p.TimeOffs)
            .HasForeignKey(t => t.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}