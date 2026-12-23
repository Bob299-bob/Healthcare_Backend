using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Data.Configurations;

public class ClinicalStaffConfiguration
    : IEntityTypeConfiguration<ClinicalStaff>
{
    public void Configure(EntityTypeBuilder<ClinicalStaff> builder)
    {
        builder.ToTable("ClinicalStaff");

        builder.HasKey(s => s.StaffId);

        builder.Property(s => s.EmployeeCode)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(s => s.EmployeeCode)
            .IsUnique();

        builder.Property(s => s.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.Department)
            .HasMaxLength(100);

        builder.Property(s => s.Phone)
            .HasMaxLength(15);

        builder.Property(s => s.IsActive)
            .HasDefaultValue(true);

        builder.Property(s => s.CreatedAt)
            .HasDefaultValueSql("SYSDATETIME()");
    }
}