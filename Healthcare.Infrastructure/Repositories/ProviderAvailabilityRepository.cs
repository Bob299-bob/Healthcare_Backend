using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;
using Healthcare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Repositories;

public class ProviderAvailabilityRepository : IProviderAvailabilityRepository
{
    private readonly HealthcareDbContext _context;

    public ProviderAvailabilityRepository(HealthcareDbContext context)
    {
        _context = context;
    }

    // Get weekly availability for a provider
    public async Task<IEnumerable<ProviderAvailability>> GetByProviderIdAsync(
        int providerId)
    {
        return await _context.ProviderAvailabilities
            .AsNoTracking()
            .Where(x => x.ProviderId == providerId)
            .OrderBy(x => x.DayOfWeek)
            .ThenBy(x => x.StartTime)
            .ToListAsync();
    }

    public async Task<ProviderAvailability?> GetAvailabilityByIdAsync(
        int availabilityId)
    {
        return await _context.ProviderAvailabilities
            .FirstOrDefaultAsync(x =>
                x.ProviderAvailabilityId == availabilityId);
    }

    public async Task AddAvailabilityAsync(
        ProviderAvailability availability)
    {
        await _context.ProviderAvailabilities.AddAsync(availability);
    }

    public Task UpdateAvailabilityAsync(
        ProviderAvailability availability)
    {
        _context.ProviderAvailabilities.Update(availability);
        return Task.CompletedTask;
    }

    // Get time-off records for a provider
    public async Task<IEnumerable<ProviderTimeOff>> GetTimeOffByProviderIdAsync(
        int providerId)
    {
        return await _context.ProviderTimeOffs
            .AsNoTracking()
            .Where(x => x.ProviderId == providerId)
            .OrderByDescending(x => x.StartDateTime)
            .ToListAsync();
    }

    public async Task<ProviderTimeOff?> GetTimeOffByIdAsync(int timeOffId)
    {
        return await _context.ProviderTimeOffs
            .FirstOrDefaultAsync(x =>
                x.ProviderTimeOffId == timeOffId);
    }

    public async Task AddTimeOffAsync(ProviderTimeOff timeOff)
    {
        await _context.ProviderTimeOffs.AddAsync(timeOff);
    }

    public Task UpdateTimeOffAsync(ProviderTimeOff timeOff)
    {
        _context.ProviderTimeOffs.Update(timeOff);
        return Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}