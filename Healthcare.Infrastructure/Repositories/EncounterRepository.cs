
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;
using Healthcare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Repositories;

public class EncounterRepository : IEncounterRepository
{
    private readonly HealthcareDbContext _context;

    public EncounterRepository(HealthcareDbContext context)
    {
        _context = context;
    }

    // GET ENCOUNTER BY ID
    public async Task<Encounter?> GetByIdAsync(int encounterId)
    {
        return await _context.Encounters
            .AsNoTracking()
            .Include(e => e.Patient)
                .ThenInclude(p => p.User)
            .Include(e => e.Provider)
                .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(e => e.EncounterId == encounterId);
    }

    // GET ENCOUNTER BY APPOINTMENT ID
    public async Task<Encounter?> GetByAppointmentIdAsync(int appointmentId)
    {
        return await _context.Encounters
            .AsNoTracking()
            .Include(e => e.Patient)
                .ThenInclude(p => p.User)
            .Include(e => e.Provider)
                .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(e => e.AppointmentId == appointmentId);
    }

    // GET ALL ENCOUNTERS OF A PATIENT
    public async Task<IEnumerable<Encounter>> GetByPatientIdAsync(int patientId)
    {
        return await _context.Encounters
            .AsNoTracking()
            .Include(e => e.Patient)
                .ThenInclude(p => p.User)
            .Include(e => e.Provider)
                .ThenInclude(p => p.User)
            .Where(e => e.PatientId == patientId)
            .OrderByDescending(e => e.CreatedAt)
            .ThenByDescending(e => e.EncounterId)
            .ToListAsync();
    }

    // GET ALL ENCOUNTERS OF A PROVIDER
    public async Task<IEnumerable<Encounter>> GetByProviderIdAsync(int providerId)
    {
        return await _context.Encounters
            .AsNoTracking()
            .Include(e => e.Patient)
                .ThenInclude(p => p.User)
            .Include(e => e.Provider)
                .ThenInclude(p => p.User)
            .Where(e => e.ProviderId == providerId)
            .OrderByDescending(e => e.CreatedAt)
            .ThenByDescending(e => e.EncounterId)
            .ToListAsync();
    }

    // GET PAGINATED ENCOUNTERS
    public async Task<(IEnumerable<Encounter> Items, int TotalCount)> GetPagedAsync(
        int? patientId,
        int? providerId,
        int pageNumber,
        int pageSize)
    {
        var query = _context.Encounters
            .AsNoTracking()
            .Include(e => e.Patient)
                .ThenInclude(p => p.User)
            .Include(e => e.Provider)
                .ThenInclude(p => p.User)
            .AsQueryable();

        // Patient can see only their own encounters
        if (patientId.HasValue)
        {
            query = query.Where(
                e => e.PatientId == patientId.Value);
        }

        // Provider can see only their assigned encounters
        if (providerId.HasValue)
        {
            query = query.Where(
                e => e.ProviderId == providerId.Value);
        }

        // Total records before pagination
        var totalCount = await query.CountAsync();

        // Fetch only requested page
        var items = await query
            .OrderByDescending(e => e.CreatedAt)
            .ThenByDescending(e => e.EncounterId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    // ADD ENCOUNTER
    public async Task AddAsync(Encounter encounter)
    {
        await _context.Encounters.AddAsync(encounter);
    }

    // UPDATE ENCOUNTER
    public Task UpdateAsync(Encounter encounter)
    {
        _context.Encounters.Update(encounter);
        return Task.CompletedTask;
    }

    // SAVE CHANGES
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
