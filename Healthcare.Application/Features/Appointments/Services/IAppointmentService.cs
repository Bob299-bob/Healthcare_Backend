
using Healthcare.Application.DTOs.Common;
using Healthcare.Application.Features.Appointments.DTOs;

namespace Healthcare.Application.Features.Appointments.Services;

public interface IAppointmentService
{
    Task<AppointmentResponseDto> BookAppointmentAsync(
        int userId,
        string userRole,
        CreateAppointmentRequestDto request);

    Task<IEnumerable<AppointmentResponseDto>> GetMyAppointmentsAsync(
        int userId);

    Task<IEnumerable<AppointmentResponseDto>> GetProviderAppointmentsAsync(
        int userId);

    Task<AppointmentResponseDto?> GetByIdAsync(int appointmentId);

    Task<PagedResponseDto<AppointmentResponseDto>> GetPagedAsync(
        int pageNumber,
        int pageSize);

    Task<AppointmentResponseDto> RescheduleAppointmentAsync(
        int appointmentId,
        int currentUserId,
        string currentUserRole,
        RescheduleAppointmentRequestDto request);

    Task CancelAppointmentAsync(
        int appointmentId,
        int userId,
        string userRole,
        CancelAppointmentRequestDto request);

    Task<IEnumerable<AvailableAppointmentSlotDto>> GetAvailableSlotsAsync(
        int providerId,
        DateOnly date,
        int? excludeAppointmentId = null);

    // COMPLETE APPOINTMENT
    Task CompleteAppointmentAsync(
        int appointmentId,
        int providerUserId);
}
