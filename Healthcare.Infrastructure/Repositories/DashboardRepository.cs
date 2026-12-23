
using Healthcare.Application.Features.Dashboard.DTOs;
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Enums;
using Healthcare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly HealthcareDbContext _context;

    public DashboardRepository(HealthcareDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        // Get today's start and end in UTC (India timezone)
        var indiaOffset = TimeSpan.FromHours(5.5);

        var todayStart = new DateTimeOffset(
            DateTime.Today,
            indiaOffset).UtcDateTime;

        var tomorrowStart = new DateTimeOffset(
            DateTime.Today.AddDays(1),
            indiaOffset).UtcDateTime;

        var summary = new DashboardSummaryDto
        {
            TotalPatients = await _context.Patients.CountAsync(),

            TotalProviders = await _context.Providers.CountAsync(),

            TotalClinicalStaff = await _context.ClinicalStaff.CountAsync(),

            TotalAppointments = await _context.Appointments.CountAsync(),

            TodayAppointments = await _context.Appointments
                .CountAsync(a =>
                    a.AppointmentDateTime >= todayStart &&
                    a.AppointmentDateTime < tomorrowStart),

            ScheduledAppointments = await _context.Appointments
                .CountAsync(a => a.Status == AppointmentStatus.Scheduled),

            CompletedAppointments = await _context.Appointments
                .CountAsync(a => a.Status == AppointmentStatus.Completed),

            CancelledAppointments = await _context.Appointments
                .CountAsync(a => a.Status == AppointmentStatus.Cancelled)
        };

        return summary;
    }
}
