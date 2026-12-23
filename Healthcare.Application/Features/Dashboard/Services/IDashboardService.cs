
using Healthcare.Application.Features.Dashboard.DTOs;

namespace Healthcare.Application.Features.Dashboard.Services;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
}
