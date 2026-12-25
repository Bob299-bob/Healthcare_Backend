
using Healthcare.Application.DTOs.Common;
using Healthcare.Application.Features.Appointments.DTOs;
using Healthcare.Application.Features.Notifications.Services;
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;
using Healthcare.Domain.Enums;

namespace Healthcare.Application.Features.Appointments.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IProviderRepository _providerRepository;
    private readonly IProviderAvailabilityRepository _availabilityRepository;
    private readonly IClinicalStaffRepository _clinicalStaffRepository;
    private readonly INotificationService _notificationService;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        IPatientRepository patientRepository,
        IProviderRepository providerRepository,
        IProviderAvailabilityRepository availabilityRepository,
        IClinicalStaffRepository clinicalStaffRepository,
        INotificationService notificationService)
    {
        _appointmentRepository = appointmentRepository;
        _patientRepository = patientRepository;
        _providerRepository = providerRepository;
        _availabilityRepository = availabilityRepository;
        _clinicalStaffRepository = clinicalStaffRepository;
        _notificationService = notificationService;
    }

    // =========================================================
    // BOOK APPOINTMENT
    // =========================================================

    public async Task<AppointmentResponseDto> BookAppointmentAsync(
        int userId,
        string userRole,
        CreateAppointmentRequestDto request)
    {
        int appointmentId =
            await _appointmentRepository.ExecuteInSerializableTransactionAsync(
                async () =>
                {
                    if (request.ProviderId <= 0)
                        throw new ArgumentException("Invalid provider.");

                    if (request.DurationMinutes <= 0)
                        throw new ArgumentException(
                            "Invalid appointment duration.");

                    if (string.IsNullOrWhiteSpace(request.ReasonForVisit))
                        throw new ArgumentException(
                            "Reason for visit is required.");

                    if (!Enum.TryParse<AppointmentType>(
                            request.AppointmentType,
                            true,
                            out var appointmentType))
                    {
                        throw new ArgumentException(
                            "Appointment type must be Regular or Emergency.");
                    }

                    DateTime startUtc =
                        EnsureUtc(request.AppointmentDateTime);

                    DateTime endUtc =
                        startUtc.AddMinutes(request.DurationMinutes);

                    DateTime startIst =
                        ConvertUtcToIndiaTime(startUtc);

                    DateTime endIst =
                        startIst.AddMinutes(request.DurationMinutes);

                    if (startUtc <= DateTime.UtcNow)
                        throw new ArgumentException(
                            "Appointment must be scheduled for a future date and time.");

                    if (startIst.Date != endIst.Date)
                        throw new ArgumentException(
                            "Appointment cannot cross midnight.");

                    Patient? patient;

                    if (userRole == "Patient")
                    {
                        patient =
                            await _patientRepository.GetByUserIdAsync(userId);
                    }
                    else if (userRole == "ClinicalStaff")
                    {
                        if (!request.PatientId.HasValue ||
                            request.PatientId.Value <= 0)
                        {
                            throw new ArgumentException(
                                "PatientId is required for Clinical Staff booking.");
                        }

                        patient =
                            await _patientRepository.GetByIdAsync(
                                request.PatientId.Value);
                    }
                    else
                    {
                        throw new UnauthorizedAccessException(
                            "Only Patients and Clinical Staff can book appointments.");
                    }

                    if (patient == null || !patient.IsActive)
                        throw new InvalidOperationException(
                            "Patient not found or inactive.");

                    var provider =
                        await _providerRepository.GetByIdAsync(
                            request.ProviderId);

                    if (provider == null || !provider.IsActive)
                        throw new InvalidOperationException(
                            "Provider not found or inactive.");

                    byte dayOfWeek =
                        GetDayOfWeekNumber(startIst);

                    var schedules =
                        await _availabilityRepository.GetByProviderIdAsync(
                            request.ProviderId);

                    var matchingSchedule = schedules.FirstOrDefault(schedule =>
                        schedule.IsActive &&
                        schedule.DayOfWeek == dayOfWeek &&
                        schedule.StartTime <= startIst.TimeOfDay &&
                        schedule.EndTime >= endIst.TimeOfDay &&
                        schedule.SlotDurationMinutes == request.DurationMinutes);

                    if (matchingSchedule == null)
                        throw new InvalidOperationException(
                            "Provider is not available at the requested time.");

                    var minutesFromStart =
                        (startIst.TimeOfDay -
                         matchingSchedule.StartTime).TotalMinutes;

                    if (minutesFromStart %
                        matchingSchedule.SlotDurationMinutes != 0)
                    {
                        throw new InvalidOperationException(
                            "Appointment time does not match the provider's available slots.");
                    }

                    var timeOffRecords =
                        await _availabilityRepository
                            .GetTimeOffByProviderIdAsync(request.ProviderId);

                    bool isOnLeave = timeOffRecords.Any(timeOff =>
                        timeOff.IsApproved &&
                        timeOff.StartDateTime < endUtc &&
                        timeOff.EndDateTime > startUtc);

                    if (isOnLeave)
                        throw new InvalidOperationException(
                            "Provider is not available due to approved time off.");

                    bool hasOverlap =
                        await _appointmentRepository
                            .HasOverlappingAppointmentAsync(
                                request.ProviderId,
                                startUtc,
                                endUtc);

                    if (hasOverlap)
                        throw new InvalidOperationException(
                            "This appointment slot is already booked.");

                    var appointment = new Appointment
                    {
                        PatientId = patient.PatientId,
                        ProviderId = provider.ProviderId,

                        AppointmentDateTime = startUtc,
                        AppointmentEndDateTime = endUtc,

                        AppointmentType = appointmentType,

                        BookingSource = userRole == "Patient"
                            ? BookingSource.Patient
                            : BookingSource.ClinicalStaff,

                        ReasonForVisit = request.ReasonForVisit.Trim(),

                        Status = AppointmentStatus.Scheduled,

                        CreatedBy = userId,
                        CreatedAt = DateTime.UtcNow,
                        ModifiedAt = DateTime.UtcNow
                    };

                    await _appointmentRepository.AddAsync(appointment);

                    await SaveWithAuditUserAsync(userId);

                    return appointment.AppointmentId;
                });

        var savedAppointment =
            await _appointmentRepository.GetByIdAsync(appointmentId);

        if (savedAppointment == null)
            throw new InvalidOperationException(
                "Appointment could not be retrieved after booking.");

        if (savedAppointment.AppointmentType == AppointmentType.Emergency)
        {
            await NotifyClinicalStaffAsync(savedAppointment);
        }

        return MapToResponse(savedAppointment);
    }

    // =========================================================
    // RESCHEDULE APPOINTMENT
    // =========================================================

    public async Task<AppointmentResponseDto> RescheduleAppointmentAsync(
        int appointmentId,
        int currentUserId,
        string currentUserRole,
        RescheduleAppointmentRequestDto request)
    {
        int updatedAppointmentId =
            await _appointmentRepository.ExecuteInSerializableTransactionAsync(
                async () =>
                {
                    if (appointmentId <= 0)
                        throw new ArgumentException(
                            "Invalid appointment ID.");

                    var appointment =
                        await _appointmentRepository.GetByIdAsync(
                            appointmentId);

                    if (appointment == null)
                        throw new KeyNotFoundException(
                            "Appointment not found.");

                    if (appointment.Status != AppointmentStatus.Scheduled)
                        throw new InvalidOperationException(
                            "Only scheduled appointments can be rescheduled.");

                    if (currentUserRole == "Patient")
                    {
                        if (appointment.Patient.UserId != currentUserId)
                        {
                            throw new UnauthorizedAccessException(
                                "You can only reschedule your own appointments.");
                        }
                    }
                    else if (currentUserRole != "ClinicalStaff" &&
                             currentUserRole != "Admin")
                    {
                        throw new UnauthorizedAccessException(
                            "You are not allowed to reschedule this appointment.");
                    }

                    DateTime newStartUtc =
                        EnsureUtc(request.NewAppointmentDateTime);

                    double durationMinutes =
                        (appointment.AppointmentEndDateTime -
                         appointment.AppointmentDateTime).TotalMinutes;

                    if (durationMinutes <= 0 ||
                        durationMinutes != Math.Truncate(durationMinutes))
                    {
                        throw new InvalidOperationException(
                            "Existing appointment duration is invalid.");
                    }

                    DateTime newEndUtc =
                        newStartUtc.AddMinutes(durationMinutes);

                    DateTime newStartIst =
                        ConvertUtcToIndiaTime(newStartUtc);

                    DateTime newEndIst =
                        newStartIst.AddMinutes(durationMinutes);

                    if (newStartUtc <= DateTime.UtcNow)
                        throw new ArgumentException(
                            "New appointment time must be in the future.");

                    if (newStartIst.Date != newEndIst.Date)
                        throw new ArgumentException(
                            "Appointment cannot cross midnight.");

                    var provider =
                        await _providerRepository.GetByIdAsync(
                            appointment.ProviderId);

                    if (provider == null || !provider.IsActive)
                        throw new InvalidOperationException(
                            "Provider not found or inactive.");

                    byte dayOfWeek =
                        GetDayOfWeekNumber(newStartIst);

                    var schedules =
                        await _availabilityRepository.GetByProviderIdAsync(
                            appointment.ProviderId);

                    var matchingSchedule = schedules.FirstOrDefault(schedule =>
                        schedule.IsActive &&
                        schedule.DayOfWeek == dayOfWeek &&
                        schedule.StartTime <= newStartIst.TimeOfDay &&
                        schedule.EndTime >= newEndIst.TimeOfDay &&
                        schedule.SlotDurationMinutes == (int)durationMinutes);

                    if (matchingSchedule == null)
                        throw new InvalidOperationException(
                            "Provider is not available at the new requested time.");

                    var minutesFromStart =
                        (newStartIst.TimeOfDay -
                         matchingSchedule.StartTime).TotalMinutes;

                    if (minutesFromStart %
                        matchingSchedule.SlotDurationMinutes != 0)
                    {
                        throw new InvalidOperationException(
                            "New appointment time does not match the provider's available slots.");
                    }

                    var timeOffRecords =
                        await _availabilityRepository
                            .GetTimeOffByProviderIdAsync(
                                appointment.ProviderId);

                    bool isOnLeave = timeOffRecords.Any(timeOff =>
                        timeOff.IsApproved &&
                        timeOff.StartDateTime < newEndUtc &&
                        timeOff.EndDateTime > newStartUtc);

                    if (isOnLeave)
                        throw new InvalidOperationException(
                            "Provider is not available due to approved time off.");

                    bool hasOverlap =
                        await _appointmentRepository
                            .HasOverlappingAppointmentAsync(
                                appointment.ProviderId,
                                newStartUtc,
                                newEndUtc,
                                appointmentId);

                    if (hasOverlap)
                        throw new InvalidOperationException(
                            "The new appointment slot is already booked.");

                    appointment.AppointmentDateTime = newStartUtc;
                    appointment.AppointmentEndDateTime = newEndUtc;
                    appointment.ModifiedAt = DateTime.UtcNow;

                    await _appointmentRepository.UpdateAsync(appointment);

                    await SaveWithAuditUserAsync(currentUserId);

                    return appointment.AppointmentId;
                });

        var updatedAppointment =
            await _appointmentRepository.GetByIdAsync(
                updatedAppointmentId);

        if (updatedAppointment == null)
            throw new InvalidOperationException(
                "Updated appointment could not be retrieved.");

        await NotifyAppointmentUsersAsync(
            updatedAppointment,
            "Appointment Rescheduled",
            $"Your appointment has been rescheduled to " +
            $"{ConvertUtcToIndiaTime(updatedAppointment.AppointmentDateTime):dd MMM yyyy hh:mm tt} IST.",
            NotificationType.AppointmentUpdate);

        return MapToResponse(updatedAppointment);
    }

    // =========================================================
    // COMPLETE APPOINTMENT - PROVIDER ONLY
    // =========================================================

    public async Task CompleteAppointmentAsync(
        int appointmentId,
        int providerUserId)
    {
        if (appointmentId <= 0)
            throw new ArgumentException("Invalid appointment ID.");

        if (providerUserId <= 0)
            throw new UnauthorizedAccessException(
                "Invalid provider user.");

        await _appointmentRepository.ExecuteInSerializableTransactionAsync(
            async () =>
            {
                var appointment =
                    await _appointmentRepository.GetByIdAsync(
                        appointmentId);

                if (appointment == null)
                    throw new KeyNotFoundException(
                        "Appointment not found.");

                var provider =
                    await _providerRepository.GetByUserIdAsync(
                        providerUserId);

                if (provider == null || !provider.IsActive)
                    throw new InvalidOperationException(
                        "Provider profile not found or inactive.");

                if (appointment.ProviderId != provider.ProviderId)
                    throw new UnauthorizedAccessException(
                        "You can only complete your own appointments.");

                if (appointment.Status != AppointmentStatus.Scheduled)
                    throw new InvalidOperationException(
                        "Only scheduled appointments can be completed.");

                DateTime appointmentEndUtc =
                    EnsureDatabaseUtc(
                        appointment.AppointmentEndDateTime);

                if (appointmentEndUtc > DateTime.UtcNow)
                    throw new InvalidOperationException(
                        "Appointment cannot be completed before its scheduled end time.");

                appointment.Status = AppointmentStatus.Completed;
                appointment.ModifiedAt = DateTime.UtcNow;

                await _appointmentRepository.UpdateAsync(appointment);

                await SaveWithAuditUserAsync(providerUserId);

                return true;
            });

        var completedAppointment =
            await _appointmentRepository.GetByIdAsync(appointmentId);

        if (completedAppointment == null)
            throw new InvalidOperationException(
                "Completed appointment could not be retrieved.");

        await NotifyAppointmentUsersAsync(
            completedAppointment,
            "Appointment Completed",
            $"Your appointment scheduled for " +
            $"{ConvertUtcToIndiaTime(completedAppointment.AppointmentDateTime):dd MMM yyyy hh:mm tt} IST " +
            "has been marked as completed.",
            NotificationType.AppointmentUpdate);
    }

    // =========================================================
    // GET AVAILABLE APPOINTMENT SLOTS
    // =========================================================

    public async Task<IEnumerable<AvailableAppointmentSlotDto>>
        GetAvailableSlotsAsync(
            int providerId,
            DateOnly date,
            int? excludeAppointmentId = null)
    {
        if (providerId <= 0)
            throw new ArgumentException("Invalid provider ID.");

        if (date == default)
            throw new ArgumentException("Invalid appointment date.");

        if (excludeAppointmentId.HasValue &&
            excludeAppointmentId.Value <= 0)
        {
            throw new ArgumentException("Invalid appointment ID.");
        }

        var provider =
            await _providerRepository.GetByIdAsync(providerId);

        if (provider == null || !provider.IsActive)
            throw new InvalidOperationException(
                "Provider not found or inactive.");

        DateTime selectedDate = date.ToDateTime(TimeOnly.MinValue);

        DateTime todayIst =
            ConvertUtcToIndiaTime(DateTime.UtcNow).Date;

        if (selectedDate.Date < todayIst)
            throw new ArgumentException(
                "Please select today or a future date.");

        byte dayOfWeek = GetDayOfWeekNumber(selectedDate);

        var schedules =
            await _availabilityRepository.GetByProviderIdAsync(providerId);

        var dailySchedules = schedules
            .Where(x =>
                x.IsActive &&
                x.DayOfWeek == dayOfWeek &&
                x.SlotDurationMinutes > 0)
            .OrderBy(x => x.StartTime)
            .ToList();

        if (!dailySchedules.Any())
            return Enumerable.Empty<AvailableAppointmentSlotDto>();

        var timeOffRecords =
            await _availabilityRepository.GetTimeOffByProviderIdAsync(
                providerId);

        var approvedTimeOff = timeOffRecords
            .Where(x => x.IsApproved)
            .ToList();

        var appointments =
            await _appointmentRepository.GetByProviderIdAsync(providerId);

        var bookedAppointments = appointments
            .Where(x =>
                x.Status == AppointmentStatus.Scheduled &&
                (!excludeAppointmentId.HasValue ||
                 x.AppointmentId != excludeAppointmentId.Value))
            .ToList();

        var availableSlots =
            new List<AvailableAppointmentSlotDto>();

        DateTime nowUtc = DateTime.UtcNow;

        foreach (var schedule in dailySchedules)
        {
            int slotDuration = schedule.SlotDurationMinutes;

            TimeSpan currentTime = schedule.StartTime;

            while (currentTime.Add(
                       TimeSpan.FromMinutes(slotDuration))
                   <= schedule.EndTime)
            {
                TimeSpan endTime = currentTime.Add(
                    TimeSpan.FromMinutes(slotDuration));

                DateTime startIst = selectedDate.Add(currentTime);
                DateTime endIst = selectedDate.Add(endTime);

                DateTime startUtc = TimeZoneInfo.ConvertTimeToUtc(
                    DateTime.SpecifyKind(
                        startIst,
                        DateTimeKind.Unspecified),
                    IndiaTimeZone);

                DateTime endUtc = TimeZoneInfo.ConvertTimeToUtc(
                    DateTime.SpecifyKind(
                        endIst,
                        DateTimeKind.Unspecified),
                    IndiaTimeZone);

                if (startUtc > nowUtc)
                {
                    bool isOnLeave = approvedTimeOff.Any(timeOff =>
                    {
                        DateTime leaveStart =
                            EnsureDatabaseUtc(timeOff.StartDateTime);

                        DateTime leaveEnd =
                            EnsureDatabaseUtc(timeOff.EndDateTime);

                        return leaveStart < endUtc &&
                               leaveEnd > startUtc;
                    });

                    bool isBooked = bookedAppointments.Any(appointment =>
                    {
                        DateTime appointmentStart =
                            EnsureDatabaseUtc(
                                appointment.AppointmentDateTime);

                        DateTime appointmentEnd =
                            EnsureDatabaseUtc(
                                appointment.AppointmentEndDateTime);

                        return appointmentStart < endUtc &&
                               appointmentEnd > startUtc;
                    });

                    if (!isOnLeave && !isBooked)
                    {
                        availableSlots.Add(
                            new AvailableAppointmentSlotDto
                            {
                                StartDateTime = startUtc,
                                EndDateTime = endUtc,
                                DisplayTime =
                                    $"{startIst:hh:mm tt} - {endIst:hh:mm tt}",
                                DurationMinutes = slotDuration
                            });
                    }
                }

                currentTime = endTime;
            }
        }

        return availableSlots
            .GroupBy(x => x.StartDateTime)
            .Select(x => x.First())
            .OrderBy(x => x.StartDateTime)
            .ToList();
    }

    // =========================================================
    // NOTIFY CLINICAL STAFF ABOUT EMERGENCY
    // =========================================================

    private async Task NotifyClinicalStaffAsync(
        Appointment appointment)
    {
        var staffMembers =
            await _clinicalStaffRepository.GetAllAsync();

        foreach (var staff in staffMembers)
        {
            if (!staff.IsActive ||
                staff.User == null ||
                !staff.User.IsActive)
                continue;

            string patientName =
                $"{appointment.Patient.FirstName} " +
                $"{appointment.Patient.LastName}";

            string providerName =
                $"{appointment.Provider.FirstName} " +
                $"{appointment.Provider.LastName}";

            string message =
                $"An emergency appointment has been booked for " +
                $"{patientName} with Dr. {providerName}. " +
                $"Appointment time: " +
                $"{ConvertUtcToIndiaTime(appointment.AppointmentDateTime):dd MMM yyyy hh:mm tt} IST.";

            await _notificationService.CreateNotificationAsync(
                staff.UserId,
                appointment.AppointmentId,
                "Emergency Appointment Booked",
                message,
                "EmergencyAppointment");
        }
    }

    // =========================================================
    // NOTIFY PATIENT, PROVIDER AND CLINICAL STAFF
    // =========================================================

    private async Task NotifyAppointmentUsersAsync(
        Appointment appointment,
        string title,
        string message,
        NotificationType notificationType)
    {
        await _notificationService.CreateNotificationAsync(
            appointment.Patient.UserId,
            appointment.AppointmentId,
            title,
            message,
            notificationType.ToString());

        await _notificationService.CreateNotificationAsync(
            appointment.Provider.UserId,
            appointment.AppointmentId,
            title,
            message,
            notificationType.ToString());

        var staffMembers =
            await _clinicalStaffRepository.GetAllAsync();

        foreach (var staff in staffMembers)
        {
            if (!staff.IsActive ||
                staff.User == null ||
                !staff.User.IsActive)
                continue;

            await _notificationService.CreateNotificationAsync(
                staff.UserId,
                appointment.AppointmentId,
                title,
                message,
                notificationType.ToString());
        }
    }

    // =========================================================
    // GET MY APPOINTMENTS
    // =========================================================

    public async Task<IEnumerable<AppointmentResponseDto>>
        GetMyAppointmentsAsync(int userId)
    {
        var patient =
            await _patientRepository.GetByUserIdAsync(userId);

        if (patient == null)
            throw new InvalidOperationException(
                "Patient profile not found.");

        var appointments =
            await _appointmentRepository.GetByPatientIdAsync(
                patient.PatientId);

        return appointments.Select(MapToResponse);
    }

    // =========================================================
    // GET PROVIDER APPOINTMENTS
    // =========================================================

    public async Task<IEnumerable<AppointmentResponseDto>>
        GetProviderAppointmentsAsync(int userId)
    {
        var provider =
            await _providerRepository.GetByUserIdAsync(userId);

        if (provider == null)
            throw new InvalidOperationException(
                "Provider profile not found.");

        var appointments =
            await _appointmentRepository.GetByProviderIdAsync(
                provider.ProviderId);

        return appointments.Select(MapToResponse);
    }

    // =========================================================
    // GET APPOINTMENT BY ID
    // =========================================================

    public async Task<AppointmentResponseDto?> GetByIdAsync(
        int appointmentId)
    {
        var appointment =
            await _appointmentRepository.GetByIdAsync(appointmentId);

        return appointment == null
            ? null
            : MapToResponse(appointment);
    }

    // =========================================================
    // PAGED APPOINTMENTS
    // =========================================================

    public async Task<PagedResponseDto<AppointmentResponseDto>> GetPagedAsync(
        int pageNumber,
        int pageSize)
    {
        if (pageNumber < 1)
            throw new ArgumentException(
                "Page number must be greater than zero.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException(
                "Page size must be between 1 and 100.");

        var (items, totalCount) =
            await _appointmentRepository.GetPagedAsync(
                pageNumber,
                pageSize);

        return new PagedResponseDto<AppointmentResponseDto>
        {
            Items = items.Select(MapToResponse).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(
                totalCount / (double)pageSize)
        };
    }

    // =========================================================
    // CANCEL APPOINTMENT
    // =========================================================

    public async Task CancelAppointmentAsync(
        int appointmentId,
        int userId,
        string userRole,
        CancelAppointmentRequestDto request)
    {
        if (appointmentId <= 0)
            throw new ArgumentException("Invalid appointment ID.");

        if (string.IsNullOrWhiteSpace(request.CancellationReason))
            throw new ArgumentException(
                "Cancellation reason is required.");

        await _appointmentRepository.ExecuteInSerializableTransactionAsync(
            async () =>
            {
                var appointment =
                    await _appointmentRepository.GetByIdAsync(
                        appointmentId);

                if (appointment == null)
                    throw new InvalidOperationException(
                        "Appointment not found.");

                if (appointment.Status != AppointmentStatus.Scheduled)
                    throw new InvalidOperationException(
                        "Only scheduled appointments can be cancelled.");

                if (userRole == "Patient" &&
                    appointment.Patient.UserId != userId)
                {
                    throw new UnauthorizedAccessException(
                        "You can only cancel your own appointments.");
                }

                if (userRole != "Patient" &&
                    userRole != "ClinicalStaff" &&
                    userRole != "Admin")
                {
                    throw new UnauthorizedAccessException(
                        "You are not allowed to cancel this appointment.");
                }

                appointment.Status = AppointmentStatus.Cancelled;

                appointment.CancellationReason =
                    request.CancellationReason.Trim();

                appointment.ModifiedAt = DateTime.UtcNow;

                await _appointmentRepository.UpdateAsync(appointment);

                await SaveWithAuditUserAsync(userId);

                return true;
            });

        var cancelledAppointment =
            await _appointmentRepository.GetByIdAsync(appointmentId);

        if (cancelledAppointment == null)
            throw new InvalidOperationException(
                "Cancelled appointment could not be retrieved.");

        await NotifyAppointmentUsersAsync(
            cancelledAppointment,
            "Appointment Cancelled",
            $"Appointment scheduled for " +
            $"{ConvertUtcToIndiaTime(cancelledAppointment.AppointmentDateTime):dd MMM yyyy hh:mm tt} IST " +
            $"has been cancelled. Reason: " +
            $"{cancelledAppointment.CancellationReason}",
            NotificationType.AppointmentCancellation);
    }

    // =========================================================
    // SAVE CHANGES WITH AUDIT USER CONTEXT
    // =========================================================

    private async Task SaveWithAuditUserAsync(int userId)
    {
        await _appointmentRepository.SetAuditUserAsync(userId);

        try
        {
            await _appointmentRepository.SaveChangesAsync();
        }
        finally
        {
            await _appointmentRepository.ClearAuditUserAsync();
        }
    }

    // =========================================================
    // TIME ZONE HELPERS
    // =========================================================

    private static readonly TimeZoneInfo IndiaTimeZone =
        GetIndiaTimeZone();

    private static TimeZoneInfo GetIndiaTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById(
                "India Standard Time");
        }
    }

    private static DateTime EnsureUtc(DateTime dateTime)
    {
        return dateTime.Kind switch
        {
            DateTimeKind.Utc => dateTime,

            DateTimeKind.Local => dateTime.ToUniversalTime(),

            DateTimeKind.Unspecified => throw new ArgumentException(
                "Please send appointment date-time in UTC format with Z at the end."),

            _ => throw new ArgumentException(
                "Invalid appointment date-time.")
        };
    }

    private static DateTime EnsureDatabaseUtc(DateTime dateTime)
    {
        return dateTime.Kind switch
        {
            DateTimeKind.Utc => dateTime,

            DateTimeKind.Local => dateTime.ToUniversalTime(),

            DateTimeKind.Unspecified =>
                DateTime.SpecifyKind(dateTime, DateTimeKind.Utc),

            _ => throw new ArgumentException(
                "Invalid database date-time value.")
        };
    }

    private static DateTime ConvertUtcToIndiaTime(DateTime utcDateTime)
    {
        return TimeZoneInfo.ConvertTimeFromUtc(
            EnsureUtc(utcDateTime),
            IndiaTimeZone);
    }

    private static byte GetDayOfWeekNumber(DateTime date)
    {
        return date.DayOfWeek == DayOfWeek.Sunday
            ? (byte)7
            : (byte)date.DayOfWeek;
    }

    // =========================================================
    // MAP ENTITY TO RESPONSE DTO
    // =========================================================

    private static AppointmentResponseDto MapToResponse(
        Appointment appointment)
    {
        return new AppointmentResponseDto
        {
            AppointmentId = appointment.AppointmentId,

            PatientId = appointment.PatientId,
            ProviderId = appointment.ProviderId,

            PatientName =
                $"{appointment.Patient?.FirstName ?? string.Empty} " +
                $"{appointment.Patient?.LastName ?? string.Empty}".Trim(),

            ProviderName =
                $"{appointment.Provider?.FirstName ?? string.Empty} " +
                $"{appointment.Provider?.LastName ?? string.Empty}".Trim(),

            AppointmentDateTime = appointment.AppointmentDateTime,
            AppointmentEndDateTime = appointment.AppointmentEndDateTime,

            AppointmentType = appointment.AppointmentType.ToString(),
            Status = appointment.Status.ToString(),

            ReasonForVisit =
                appointment.ReasonForVisit ?? string.Empty,

            CreatedAt = appointment.CreatedAt
        };
    }
}
