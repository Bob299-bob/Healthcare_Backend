
using System.Data;
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;
using Healthcare.Domain.Enums;
using Healthcare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly HealthcareDbContext _context;

    public AppointmentRepository(HealthcareDbContext context)
    {
        _context = context;
    }

    public async Task<Appointment?> GetByIdAsync(int appointmentId)
    {
        return await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Provider)
                .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);
    }

    public async Task<IEnumerable<Appointment>> GetByPatientIdAsync(
        int patientId)
    {
        return await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Provider)
                .ThenInclude(p => p.User)
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.AppointmentDateTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetByProviderIdAsync(
        int providerId)
    {
        return await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Provider)
                .ThenInclude(p => p.User)
            .Where(a => a.ProviderId == providerId)
            .OrderBy(a => a.AppointmentDateTime)
            .ToListAsync();
    }

    public async Task<(IEnumerable<Appointment> Items, int TotalCount)>
        GetPagedAsync(int pageNumber, int pageSize)
    {
        var query = _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Provider)
                .ThenInclude(p => p.User)
            .OrderByDescending(a => a.AppointmentDateTime);

        int totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<bool> HasOverlappingAppointmentAsync(
        int providerId,
        DateTime startDateTime,
        DateTime endDateTime,
        int? excludeAppointmentId = null)
    {
        // PostgreSQL timestamptz requires UTC DateTime values.
        startDateTime = ToUtc(startDateTime);
        endDateTime = ToUtc(endDateTime);

        var query = _context.Appointments.Where(a =>
            a.ProviderId == providerId &&
            a.Status == AppointmentStatus.Scheduled &&
            a.AppointmentDateTime < endDateTime &&
            a.AppointmentEndDateTime > startDateTime);

        if (excludeAppointmentId.HasValue)
        {
            query = query.Where(a =>
                a.AppointmentId != excludeAppointmentId.Value);
        }

        return await query.AnyAsync();
    }

    private static DateTime ToUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            DateTimeKind.Unspecified =>
                DateTime.SpecifyKind(value, DateTimeKind.Utc),
            _ => value
        };
    }

    public async Task AddAsync(Appointment appointment)
    {
        await _context.Appointments.AddAsync(appointment);
    }

    public Task UpdateAsync(Appointment appointment)
    {
        _context.Appointments.Update(appointment);
        return Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    // POSTGRESQL AUDIT USER CONTEXT
    public async Task SetAuditUserAsync(int userId)
    {
        if (userId <= 0)
        {
            throw new ArgumentException("Invalid audit user ID.");
        }

        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT set_config('app.current_user_id', {userId.ToString()}, true)");
    }

    public async Task ClearAuditUserAsync()
    {
        await _context.Database.ExecuteSqlRawAsync(
            "SELECT set_config('app.current_user_id', '', true)");
    }

    // SERIALIZABLE TRANSACTION
    public async Task<T> ExecuteInSerializableTransactionAsync<T>(
        Func<Task<T>> operation)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            var result = await operation();

            await transaction.CommitAsync();

            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
