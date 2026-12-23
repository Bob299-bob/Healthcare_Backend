
using Healthcare.Application.Features.Dashboard.DTOs;
using Healthcare.Application.Interfaces.Repositories;

namespace Healthcare.Application.Features.Dashboard.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardService(IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        return await _dashboardRepository.GetDashboardSummaryAsync();
    }
}
