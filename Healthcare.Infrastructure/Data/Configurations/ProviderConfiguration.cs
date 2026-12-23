using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Data.Configurations;

public class ProviderConfiguration : IEntityTypeConfiguration<Provider>
{
    public void Configure(EntityTypeBuilder<Provider> builder)
    {
        builder.ToTable("Providers");

        builder.HasKey(p => p.ProviderId);

        builder.Property(p => p.LicenseNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(p => p.LicenseNumber)
            .IsUnique();

        builder.HasIndex(p => p.SpecializationId)
            .HasDatabaseName("IX_Providers_Specialization");

        builder.Property(p => p.IsActive)
            .HasDefaultValue(true);

        builder.Property(p => p.CreatedAt)
            .HasDefaultValueSql("SYSDATETIME()");

        // One Specialization -> Many Providers
        builder.HasOne(p => p.Specialization)
            .WithMany(s => s.Providers)
            .HasForeignKey(p => p.SpecializationId)
            .OnDelete(DeleteBehavior.Restrict);

        // One User -> One Provider Profile
        // Already configured in UserConfiguration.
    }
}