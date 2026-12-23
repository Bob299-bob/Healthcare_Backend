using Healthcare.Domain.Entities;

namespace Healthcare.Application.Interfaces.Repositories;

public interface IPatientRepository
{
    Task<IEnumerable<Patient>> GetAllAsync();

    Task<(IEnumerable<Patient> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize);

    Task<Patient?> GetByIdAsync(int patientId);

    Task<Patient?> GetByUserIdAsync(int userId);

    Task AddAsync(Patient patient);

    Task UpdateAsync(Patient patient);

    Task<bool> ExistsAsync(int patientId);

    Task<int> SaveChangesAsync();
}