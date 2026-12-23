
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;
using Healthcare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly HealthcareDbContext _context;

    public NotificationRepository(HealthcareDbContext context)
    {
        _context = context;
    }

    // GET ALL NOTIFICATIONS OF A USER
    public async Task<IEnumerable<Notification>> GetByUserIdAsync(
        int userId)
    {
        return await _context.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.NotificationId)
            .ToListAsync();
    }

    // GET NOTIFICATION BY ID
    public async Task<Notification?> GetByIdAsync(int notificationId)
    {
        return await _context.Notifications
            .FirstOrDefaultAsync(n =>
                n.NotificationId == notificationId);
    }

    // GET UNREAD NOTIFICATIONS
    public async Task<IEnumerable<Notification>> GetUnreadByUserIdAsync(
        int userId)
    {
        return await _context.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId && !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.NotificationId)
            .ToListAsync();
    }

    // GET PAGINATED NOTIFICATIONS
    public async Task<(IEnumerable<Notification> Items, int TotalCount)>
        GetPagedAsync(
            int userId,
            int pageNumber,
            int pageSize)
    {
        var query = _context.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.NotificationId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    // ADD NOTIFICATION
    public async Task AddAsync(Notification notification)
    {
        await _context.Notifications.AddAsync(notification);
    }

    // UPDATE NOTIFICATION
    public Task UpdateAsync(Notification notification)
    {
        _context.Notifications.Update(notification);
        return Task.CompletedTask;
    }

    // SAVE CHANGES
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
