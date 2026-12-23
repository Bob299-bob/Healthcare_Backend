using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Data.Configurations;

public class SpecializationConfiguration
    : IEntityTypeConfiguration<Specialization>
{
    public void Configure(EntityTypeBuilder<Specialization> builder)
    {
        builder.ToTable("Specializations");

        builder.HasKey(s => s.SpecializationId);

        builder.Property(s => s.SpecializationName)
            .IsRequired();

        builder.HasIndex(s => s.SpecializationName)
            .IsUnique();

        builder.Property(s => s.IsActive)
            .HasDefaultValue(true);

        builder.Property(s => s.CreatedAt)
            .HasDefaultValueSql("SYSDATETIME()");
    }
}