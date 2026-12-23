using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Data.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");

        builder.HasKey(p => p.PatientId);

        builder.Property(p => p.DateOfBirth)
            .HasColumnType("date");

        builder.Property(p => p.Gender)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.BloodGroup)
            .HasMaxLength(5);

        builder.Property(p => p.CreatedAt)
            .HasDefaultValueSql("SYSDATETIME()");

        builder.Property(p => p.IsActive)
            .HasDefaultValue(true);

        // One User -> One Patient Profile
        // This relationship is already configured in UserConfiguration.

        // Patient Created By User
        builder.HasOne(p => p.CreatedByUser)
            .WithMany()
            .HasForeignKey(p => p.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Index
        builder.HasIndex(p => new { p.FirstName, p.LastName })
            .HasDatabaseName("IX_Patients_Name");
    }
}