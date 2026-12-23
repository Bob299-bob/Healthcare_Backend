
using Healthcare.Domain.Entities;

namespace Healthcare.Application.Interfaces.Repositories;

public interface IEncounterRepository
{
    Task<Encounter?> GetByIdAsync(int encounterId);

    Task<Encounter?> GetByAppointmentIdAsync(int appointmentId);

    Task<IEnumerable<Encounter>> GetByPatientIdAsync(int patientId);

    Task<IEnumerable<Encounter>> GetByProviderIdAsync(int providerId);

    Task<(IEnumerable<Encounter> Items, int TotalCount)> GetPagedAsync(
        int? patientId,
        int? providerId,
        int pageNumber,
        int pageSize);

    Task AddAsync(Encounter encounter);

    Task UpdateAsync(Encounter encounter);

    Task<int> SaveChangesAsync();
}
