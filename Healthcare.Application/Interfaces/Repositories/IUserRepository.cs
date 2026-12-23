using Healthcare.Domain.Entities;

namespace Healthcare.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int userId);
    Task<bool> EmailExistsAsync(string email);
    Task<int?> GetRoleIdByNameAsync(string roleName);
    Task AddAsync(User user);
    Task<int> SaveChangesAsync();
}