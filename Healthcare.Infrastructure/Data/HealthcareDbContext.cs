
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

    public DbSet<AppointmentAudit> AppointmentAudit
        => Set<AppointmentAudit>();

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
        var indiaOffset = TimeSpan.FromHours(5.5);

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Unchanged ||
                entry.State == EntityState.Detached)
            {
                continue;
            }

            foreach (var property in entry.Properties)
            {
                if (property.CurrentValue is not DateTime dateTime)
                    continue;

                if (dateTime.Kind == DateTimeKind.Utc)
                    continue;

                // Protect default and boundary values from UTC underflow.
                if (dateTime == DateTime.MinValue ||
                    dateTime == DateTime.MaxValue)
                {
                    property.CurrentValue =
                        DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);

                    continue;
                }

                if (dateTime.Kind == DateTimeKind.Local)
                {
                    property.CurrentValue = dateTime.ToUniversalTime();
                    continue;
                }

                // Treat Unspecified DateTime as Indian Standard Time.
                // Avoid subtracting the offset beyond DateTime.MinValue.
                if (dateTime.Ticks <=
                    DateTime.MinValue.Ticks + indiaOffset.Ticks)
                {
                    property.CurrentValue =
                        DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);

                    continue;
                }

                property.CurrentValue =
                    new DateTimeOffset(dateTime, indiaOffset).UtcDateTime;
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
