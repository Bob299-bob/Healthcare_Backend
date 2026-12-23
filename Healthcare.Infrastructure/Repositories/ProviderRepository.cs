using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;
using Healthcare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Repositories;

public class ProviderRepository : IProviderRepository
{
    private readonly HealthcareDbContext _context;

    public ProviderRepository(HealthcareDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Provider>> GetAllAsync()
    {
        return await _context.Providers
            .Include(p => p.User)
            .Include(p => p.Specialization)
            .AsNoTracking()
            .OrderBy(p => p.ProviderId)
            .ToListAsync();
    }

    public async Task<(IEnumerable<Provider> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize)
    {
        var query = _context.Providers
            .AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Specialization)
            .OrderBy(p => p.ProviderId);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Provider?> GetByIdAsync(int providerId)
    {
        return await _context.Providers
            .Include(p => p.User)
            .Include(p => p.Specialization)
            .FirstOrDefaultAsync(p => p.ProviderId == providerId);
    }

    public async Task<Provider?> GetByUserIdAsync(int userId)
    {
        return await _context.Providers
            .Include(p => p.User)
            .Include(p => p.Specialization)
            .FirstOrDefaultAsync(p => p.UserId == userId);
    }

    public async Task AddAsync(Provider provider)
    {
        await _context.Providers.AddAsync(provider);
    }

    public Task UpdateAsync(Provider provider)
    {
        _context.Providers.Update(provider);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(int providerId)
    {
        return await _context.Providers
            .AnyAsync(p => p.ProviderId == providerId);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}