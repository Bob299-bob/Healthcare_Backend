
using Healthcare.Application.Interfaces;
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Application.Features.DocBrain.Interfaces;
using Healthcare.Infrastructure.Data;
using Healthcare.Infrastructure.Repositories;
using Healthcare.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Healthcare.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // PostgreSQL Database Connection
        services.AddDbContext<HealthcareDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProviderRepository, ProviderRepository>();
        services.AddScoped<IClinicalStaffRepository, ClinicalStaffRepository>();
        services.AddScoped<IProviderAvailabilityRepository, ProviderAvailabilityRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IDashboardRepository, DashboardRepository>();
        services.AddScoped<IEncounterRepository, EncounterRepository>();
        services.AddScoped<IUserManagementRepository, UserManagementRepository>();

        // Existing Services
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IJwtService, JwtService>();

        // DocBrain Python API Integration
        services.AddHttpClient<IDocBrainService, DocBrainService>(
            (serviceProvider, client) =>
            {
                var config = serviceProvider
                    .GetRequiredService<IConfiguration>();

                var baseUrl = config["DocBrain:BaseUrl"];

                if (string.IsNullOrWhiteSpace(baseUrl))
                {
                    throw new InvalidOperationException(
                        "DocBrain BaseUrl is not configured.");
                }

                client.BaseAddress = new Uri(baseUrl);
                client.Timeout = TimeSpan.FromMinutes(5);
            });

        return services;
    }
}
