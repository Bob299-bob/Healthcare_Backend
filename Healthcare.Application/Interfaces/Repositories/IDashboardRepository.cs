
using Healthcare.Application.Features.Dashboard.DTOs;

namespace Healthcare.Application.Interfaces.Repositories;

public interface IDashboardRepository
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
}
