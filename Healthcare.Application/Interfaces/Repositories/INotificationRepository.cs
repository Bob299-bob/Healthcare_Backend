
using Healthcare.Domain.Entities;

namespace Healthcare.Application.Interfaces.Repositories;

public interface INotificationRepository
{
    Task<IEnumerable<Notification>> GetByUserIdAsync(int userId);

    Task<Notification?> GetByIdAsync(int notificationId);

    Task<IEnumerable<Notification>> GetUnreadByUserIdAsync(int userId);

    Task<(IEnumerable<Notification> Items, int TotalCount)> GetPagedAsync(
        int userId,
        int pageNumber,
        int pageSize);

    Task AddAsync(Notification notification);

    Task UpdateAsync(Notification notification);

    Task<int> SaveChangesAsync();
}
