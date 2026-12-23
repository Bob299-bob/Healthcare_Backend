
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
        // India Standard Time (UTC +05:30)
        var indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows()
                ? "India Standard Time"
                : "Asia/Kolkata"
        );

        var utcNow = DateTimeOffset.UtcNow;

        // Get current date in India
        var indiaNow = TimeZoneInfo.ConvertTime(
            utcNow,
            indiaTimeZone
        );

        // Start of today in India
        var todayStartIndia = new DateTimeOffset(
            indiaNow.Year,
            indiaNow.Month,
            indiaNow.Day,
            0, 0, 0,
            indiaTimeZone.GetUtcOffset(utcNow)
        );

        // Start of tomorrow in India
        var tomorrowStartIndia = todayStartIndia.AddDays(1);

        // Convert India time to UTC for database comparison
        var todayStart = todayStartIndia.UtcDateTime;
        var tomorrowStart = tomorrowStartIndia.UtcDateTime;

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
