using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;
using Healthcare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Repositories;

public class ClinicalStaffRepository : IClinicalStaffRepository
{
    private readonly HealthcareDbContext _context;

    public ClinicalStaffRepository(HealthcareDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ClinicalStaff>> GetAllAsync()
    {
        return await _context.ClinicalStaff
            .Include(s => s.User)
            .AsNoTracking()
            .OrderBy(s => s.StaffId)
            .ToListAsync();
    }

    public async Task<(IEnumerable<ClinicalStaff> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize)
    {
        var query = _context.ClinicalStaff
            .AsNoTracking()
            .Include(s => s.User)
            .OrderBy(s => s.StaffId);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<ClinicalStaff?> GetByIdAsync(int staffId)
    {
        return await _context.ClinicalStaff
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.StaffId == staffId);
    }

    public async Task<ClinicalStaff?> GetByUserIdAsync(int userId)
    {
        return await _context.ClinicalStaff
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.UserId == userId);
    }

    public async Task AddAsync(ClinicalStaff staff)
    {
        await _context.ClinicalStaff.AddAsync(staff);
    }

    public Task UpdateAsync(ClinicalStaff staff)
    {
        _context.ClinicalStaff.Update(staff);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(int staffId)
    {
        return await _context.ClinicalStaff
            .AnyAsync(s => s.StaffId == staffId);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}