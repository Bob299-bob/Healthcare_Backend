
namespace Healthcare.Application.Features.Dashboard.DTOs;

public class DashboardSummaryDto
{
    public int TotalPatients { get; set; }

    public int TotalProviders { get; set; }

    public int TotalClinicalStaff { get; set; }

    public int TotalAppointments { get; set; }

    public int TodayAppointments { get; set; }

    public int ScheduledAppointments { get; set; }

    public int CompletedAppointments { get; set; }

    public int CancelledAppointments { get; set; }
}
