using Healthcare.Domain.Entities;

namespace Healthcare.Application.Interfaces.Repositories;

public interface IProviderRepository
{
    Task<IEnumerable<Provider>> GetAllAsync();

    Task<(IEnumerable<Provider> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize);

    Task<Provider?> GetByIdAsync(int providerId);

    Task<Provider?> GetByUserIdAsync(int userId);

    Task AddAsync(Provider provider);

    Task UpdateAsync(Provider provider);

    Task<bool> ExistsAsync(int providerId);

    Task<int> SaveChangesAsync();
}