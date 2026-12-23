using Healthcare.Domain.Entities;

namespace Healthcare.Application.Interfaces.Repositories;

public interface IProviderAvailabilityRepository
{
    // Weekly availability
    Task<IEnumerable<ProviderAvailability>> GetByProviderIdAsync(int providerId);

    Task<ProviderAvailability?> GetAvailabilityByIdAsync(int availabilityId);

    Task AddAvailabilityAsync(ProviderAvailability availability);

    Task UpdateAvailabilityAsync(ProviderAvailability availability);

    // Provider time off
    Task<IEnumerable<ProviderTimeOff>> GetTimeOffByProviderIdAsync(int providerId);

    Task<ProviderTimeOff?> GetTimeOffByIdAsync(int timeOffId);

    Task AddTimeOffAsync(ProviderTimeOff timeOff);

    Task UpdateTimeOffAsync(ProviderTimeOff timeOff);

    Task<int> SaveChangesAsync();
}