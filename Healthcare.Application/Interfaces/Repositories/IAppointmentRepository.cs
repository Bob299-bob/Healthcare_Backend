
using Healthcare.Domain.Entities;

namespace Healthcare.Application.Interfaces.Repositories;

public interface IAppointmentRepository
{
    Task<Appointment?> GetByIdAsync(int appointmentId);

    Task<IEnumerable<Appointment>> GetByPatientIdAsync(int patientId);

    Task<IEnumerable<Appointment>> GetByProviderIdAsync(int providerId);

    Task<(IEnumerable<Appointment> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize);

    Task<bool> HasOverlappingAppointmentAsync(
        int providerId,
        DateTime startDateTime,
        DateTime endDateTime,
        int? excludeAppointmentId = null);

    Task<T> ExecuteInSerializableTransactionAsync<T>(
        Func<Task<T>> operation);

    Task SetAuditUserAsync(int userId);

    Task ClearAuditUserAsync();

    Task AddAsync(Appointment appointment);

    Task UpdateAsync(Appointment appointment);

    Task<int> SaveChangesAsync();
}
