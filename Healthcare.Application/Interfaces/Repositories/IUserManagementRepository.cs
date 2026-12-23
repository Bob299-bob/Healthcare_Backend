
using Healthcare.Domain.Entities;

namespace Healthcare.Application.Interfaces.Repositories;

public interface IUserManagementRepository
{
    Task<IEnumerable<User>> GetAllUsersAsync();

    Task<User?> GetUserByIdAsync(int userId);

    Task<(IEnumerable<User> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize);

    Task UpdateUserAsync(User user);

    Task<int> SaveChangesAsync();
}
