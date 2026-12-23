using Healthcare.Domain.Entities;

namespace Healthcare.Application.Interfaces.Repositories;

public interface IClinicalStaffRepository
{
    Task<IEnumerable<ClinicalStaff>> GetAllAsync();

    Task<(IEnumerable<ClinicalStaff> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize);

    Task<ClinicalStaff?> GetByIdAsync(int staffId);

    Task<ClinicalStaff?> GetByUserIdAsync(int userId);

    Task AddAsync(ClinicalStaff staff);

    Task UpdateAsync(ClinicalStaff staff);

    Task<bool> ExistsAsync(int staffId);

    Task<int> SaveChangesAsync();
}