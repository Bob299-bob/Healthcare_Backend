
using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Data;

public class HealthcareDbContext : DbContext
{
    public HealthcareDbContext(
        DbContextOptions<HealthcareDbContext> options)
        : base(options)
    {
    }

    // Authentication and User Management
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();

    // Patient Management
    public DbSet<Patient> Patients => Set<Patient>();

    // Provider Management
    public DbSet<Specialization> Specializations => Set<Specialization>();
    public DbSet<Provider> Providers => Set<Provider>();

    // Clinical Staff Management
    public DbSet<ClinicalStaff> ClinicalStaff => Set<ClinicalStaff>();

    // Provider Availability Management
    public DbSet<ProviderAvailability> ProviderAvailabilities
        => Set<ProviderAvailability>();

    public DbSet<ProviderTimeOff> ProviderTimeOffs
        => Set<ProviderTimeOff>();

    // Appointment Management
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<AppointmentAudit> AppointmentAudit => Set<AppointmentAudit>();

    // Encounter Management
    public DbSet<Encounter> Encounters => Set<Encounter>();

    // Notification Management
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(HealthcareDbContext).Assembly);
    }

    // Normalize DateTime values before saving to PostgreSQL
    private void NormalizeDateTimes()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            foreach (var property in entry.Properties)
            {
                if (property.CurrentValue is not DateTime dateTime)
                    continue;

                if (dateTime.Kind == DateTimeKind.Utc)
                    continue;

                if (dateTime.Kind == DateTimeKind.Local)
                {
                    property.CurrentValue = dateTime.ToUniversalTime();
                }
                else
                {
                    // Unspecified DateTime is treated as India Standard Time.
                    property.CurrentValue =
                        new DateTimeOffset(
                            dateTime,
                            TimeSpan.FromHours(5.5))
                        .UtcDateTime;
                }
            }
        }
    }

    public override int SaveChanges()
    {
        NormalizeDateTimes();
        return base.SaveChanges();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        NormalizeDateTimes();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        NormalizeDateTimes();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        NormalizeDateTimes();
        return base.SaveChangesAsync(
            acceptAllChangesOnSuccess,
            cancellationToken);
    }
}
