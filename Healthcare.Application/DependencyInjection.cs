using Healthcare.Application.Features.Auth.Services;
using Healthcare.Application.Features.Patients.Services;
using Microsoft.Extensions.DependencyInjection;
using Healthcare.Application.Features.Providers.Services;
using Healthcare.Application.Features.ClinicalStaff.Services;
using Healthcare.Application.Features.Appointments.Services;
using Healthcare.Application.Features.Notifications.Services;
using Healthcare.Application.Features.Encounters.Services;
using Healthcare.Application.Features.Dashboard.Services;
using Healthcare.Application.Features.UserManagement.Services;
namespace Healthcare.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IPatientService, PatientService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserManagementService, UserManagementService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IProviderService, ProviderService>();
        services.AddScoped<IClinicalStaffService, ClinicalStaffService>();
        services.AddScoped<
    IProviderAvailabilityService,
    ProviderAvailabilityService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IEncounterService, EncounterService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        return services;
    }
}