
using Healthcare.Application.Features.Providers.DTOs;
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;
using Healthcare.Domain.Enums;

namespace Healthcare.Application.Features.Providers.Services;

public class ProviderAvailabilityService : IProviderAvailabilityService
{
    private readonly IProviderAvailabilityRepository _availabilityRepository;
    private readonly IProviderRepository _providerRepository;
    private readonly IAppointmentRepository _appointmentRepository;

    public ProviderAvailabilityService(
        IProviderAvailabilityRepository availabilityRepository,
        IProviderRepository providerRepository,
        IAppointmentRepository appointmentRepository)
    {
        _availabilityRepository = availabilityRepository;
        _providerRepository = providerRepository;
        _appointmentRepository = appointmentRepository;
    }

    // GET PROVIDER'S WEEKLY AVAILABILITY
    public async Task<IEnumerable<ProviderAvailabilityResponseDto>>
        GetAvailabilityAsync(int providerId)
    {
        var availability =
            await _availabilityRepository.GetByProviderIdAsync(providerId);

        return availability.Select(MapAvailability);
    }

    // CREATE WEEKLY AVAILABILITY
    public async Task<ProviderAvailabilityResponseDto>
        CreateAvailabilityAsync(
            CreateProviderAvailabilityRequestDto request)
    {
        ValidateAvailability(request);

        if (!await _providerRepository.ExistsAsync(request.ProviderId))
            throw new ArgumentException("Provider not found.");

        var existing =
            await _availabilityRepository.GetByProviderIdAsync(
                request.ProviderId);

        bool hasOverlap = existing.Any(x =>
            x.IsActive &&
            x.DayOfWeek == request.DayOfWeek &&
            x.StartTime < request.EndTime &&
            x.EndTime > request.StartTime);

        if (hasOverlap)
            throw new InvalidOperationException(
                "This schedule overlaps with an existing schedule.");

        var availability = new ProviderAvailability
        {
            ProviderId = request.ProviderId,
            DayOfWeek = request.DayOfWeek,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            SlotDurationMinutes = request.SlotDurationMinutes,
            IsActive = true
        };

        await _availabilityRepository.AddAvailabilityAsync(availability);
        await _availabilityRepository.SaveChangesAsync();

        return MapAvailability(availability);
    }

    // UPDATE WEEKLY AVAILABILITY
    public async Task UpdateAvailabilityAsync(
        int availabilityId,
        CreateProviderAvailabilityRequestDto request)
    {
        ValidateAvailability(request);

        await _appointmentRepository.ExecuteInSerializableTransactionAsync(
            async () =>
            {
                var availability =
                    await _availabilityRepository.GetAvailabilityByIdAsync(
                        availabilityId);

                if (availability == null)
                    throw new ArgumentException(
                        "Availability record not found.");

                if (availability.ProviderId != request.ProviderId)
                    throw new ArgumentException(
                        "The availability does not belong to this provider.");

                var existingSchedules =
                    (await _availabilityRepository.GetByProviderIdAsync(
                        request.ProviderId)).ToList();

                bool hasOverlap = existingSchedules.Any(x =>
                    x.ProviderAvailabilityId != availabilityId &&
                    x.IsActive &&
                    x.DayOfWeek == request.DayOfWeek &&
                    x.StartTime < request.EndTime &&
                    x.EndTime > request.StartTime);

                if (hasOverlap)
                    throw new InvalidOperationException(
                        "This schedule overlaps with another schedule.");

                // Create a temporary list of the proposed schedules.
                var proposedSchedules = existingSchedules
                    .Where(x => x.ProviderAvailabilityId != availabilityId)
                    .ToList();

                proposedSchedules.Add(new ProviderAvailability
                {
                    ProviderId = request.ProviderId,
                    DayOfWeek = request.DayOfWeek,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    SlotDurationMinutes = request.SlotDurationMinutes,
                    IsActive = availability.IsActive
                });

                // Retrieve provider appointments.
                var appointments =
                    await _appointmentRepository.GetByProviderIdAsync(
                        request.ProviderId);

                DateTime now = DateTime.Now;

                // Check future scheduled appointments affected by the change.
                var affectedAppointments = appointments.Where(a =>
                    a.Status == AppointmentStatus.Scheduled &&
                    a.AppointmentDateTime >= now &&
                    (
                        GetDayOfWeekNumber(a.AppointmentDateTime) ==
                            availability.DayOfWeek ||
                        GetDayOfWeekNumber(a.AppointmentDateTime) ==
                            request.DayOfWeek
                    ));

                foreach (var appointment in affectedAppointments)
                {
                    byte appointmentDay =
                        GetDayOfWeekNumber(
                            appointment.AppointmentDateTime);

                    double duration =
                        (appointment.AppointmentEndDateTime -
                         appointment.AppointmentDateTime).TotalMinutes;

                    bool fitsSchedule = proposedSchedules.Any(schedule =>
                    {
                        if (!schedule.IsActive ||
                            schedule.DayOfWeek != appointmentDay ||
                            schedule.StartTime >
                                appointment.AppointmentDateTime.TimeOfDay ||
                            schedule.EndTime <
                                appointment.AppointmentEndDateTime.TimeOfDay ||
                            duration != schedule.SlotDurationMinutes)
                        {
                            return false;
                        }

                        double minutesFromStart =
                            (appointment.AppointmentDateTime.TimeOfDay -
                             schedule.StartTime).TotalMinutes;

                        return minutesFromStart %
                            schedule.SlotDurationMinutes == 0;
                    });

                    if (!fitsSchedule)
                    {
                        throw new InvalidOperationException(
                            $"Cannot update availability. Existing appointment " +
                            $"{appointment.AppointmentId} on " +
                            $"{appointment.AppointmentDateTime:dd MMM yyyy hh:mm tt} " +
                            "would fall outside the provider's new schedule.");
                    }
                }

                // Save only after all appointment checks pass.
                availability.DayOfWeek = request.DayOfWeek;
                availability.StartTime = request.StartTime;
                availability.EndTime = request.EndTime;
                availability.SlotDurationMinutes =
                    request.SlotDurationMinutes;

                await _availabilityRepository.UpdateAvailabilityAsync(
                    availability);

                await _availabilityRepository.SaveChangesAsync();

                return true;
            });
    }

    // GET PROVIDER'S TIME-OFF RECORDS
    public async Task<IEnumerable<ProviderTimeOffResponseDto>>
        GetTimeOffAsync(int providerId)
    {
        var records =
            await _availabilityRepository.GetTimeOffByProviderIdAsync(
                providerId);

        return records.Select(MapTimeOff);
    }

    // SUBMIT A TIME-OFF REQUEST
    public async Task<ProviderTimeOffResponseDto>
        CreateTimeOffAsync(
            int providerId,
            CreateProviderTimeOffRequestDto request)
    {
        if (!await _providerRepository.ExistsAsync(providerId))
            throw new ArgumentException("Provider not found.");

        if (request.StartDateTime <= DateTime.Now)
            throw new ArgumentException(
                "Time-off must start in the future.");

        if (request.EndDateTime <= request.StartDateTime)
            throw new ArgumentException(
                "End date and time must be after start date and time.");

        var timeOff = new ProviderTimeOff
        {
            ProviderId = providerId,
            StartDateTime = request.StartDateTime,
            EndDateTime = request.EndDateTime,
            Reason = request.Reason,
            IsApproved = false
        };

        await _availabilityRepository.AddTimeOffAsync(timeOff);
        await _availabilityRepository.SaveChangesAsync();

        return MapTimeOff(timeOff);
    }

    // ADMIN APPROVES OR REJECTS TIME-OFF
    // ADMIN APPROVES OR REJECTS TIME-OFF
    public async Task ReviewTimeOffAsync(
        int timeOffId,
        bool isApproved)
    {
        await _appointmentRepository.ExecuteInSerializableTransactionAsync(
            async () =>
            {
                var timeOff =
                    await _availabilityRepository.GetTimeOffByIdAsync(
                        timeOffId);

                if (timeOff == null)
                    throw new ArgumentException(
                        "Time-off request not found.");

                if (isApproved)
                {
                    // Ensure DateTime values are UTC before PostgreSQL query.
                    DateTime startDateTime =
                        DateTime.SpecifyKind(
                            timeOff.StartDateTime,
                            DateTimeKind.Utc);

                    DateTime endDateTime =
                        DateTime.SpecifyKind(
                            timeOff.EndDateTime,
                            DateTimeKind.Utc);

                    bool hasAppointmentConflict =
                        await _appointmentRepository
                            .HasOverlappingAppointmentAsync(
                                timeOff.ProviderId,
                                startDateTime,
                                endDateTime);

                    if (hasAppointmentConflict)
                    {
                        throw new InvalidOperationException(
                            "Time-off cannot be approved because the provider " +
                            "has scheduled appointments during this period.");
                    }
                }

                timeOff.IsApproved = isApproved;

                await _availabilityRepository.UpdateTimeOffAsync(timeOff);

                await _availabilityRepository.SaveChangesAsync();

                return true;
            });
    }

    // VALIDATE WEEKLY SCHEDULE
    private static void ValidateAvailability(
        CreateProviderAvailabilityRequestDto request)
    {
        if (request.ProviderId <= 0)
            throw new ArgumentException(
                "Valid ProviderId is required.");

        if (request.DayOfWeek < 1 || request.DayOfWeek > 7)
            throw new ArgumentException(
                "DayOfWeek must be between 1 and 7.");

        if (request.StartTime >= request.EndTime)
            throw new ArgumentException(
                "End time must be after start time.");

        if (request.SlotDurationMinutes <= 0)
            throw new ArgumentException(
                "Slot duration must be greater than zero.");

        if ((request.EndTime - request.StartTime).TotalMinutes
            < request.SlotDurationMinutes)
        {
            throw new ArgumentException(
                "The schedule must be at least one slot long.");
        }
    }

    // CONVERT DAY OF WEEK
    private static byte GetDayOfWeekNumber(DateTime date)
    {
        return date.DayOfWeek == DayOfWeek.Sunday
            ? (byte)7
            : (byte)date.DayOfWeek;
    }

    // MAP AVAILABILITY ENTITY TO RESPONSE DTO
    private static ProviderAvailabilityResponseDto MapAvailability(
        ProviderAvailability availability)
    {
        string[] days =
        {
            "Monday",
            "Tuesday",
            "Wednesday",
            "Thursday",
            "Friday",
            "Saturday",
            "Sunday"
        };

        return new ProviderAvailabilityResponseDto
        {
            ProviderAvailabilityId =
                availability.ProviderAvailabilityId,

            ProviderId = availability.ProviderId,

            DayOfWeek = availability.DayOfWeek,

            DayName = days[availability.DayOfWeek - 1],

            StartTime = availability.StartTime,

            EndTime = availability.EndTime,

            SlotDurationMinutes =
                availability.SlotDurationMinutes,

            IsActive = availability.IsActive
        };
    }

    // MAP TIME-OFF ENTITY TO RESPONSE DTO
    private static ProviderTimeOffResponseDto MapTimeOff(
        ProviderTimeOff timeOff)
    {
        return new ProviderTimeOffResponseDto
        {
            ProviderTimeOffId = timeOff.ProviderTimeOffId,
            ProviderId = timeOff.ProviderId,
            StartDateTime = timeOff.StartDateTime,
            EndDateTime = timeOff.EndDateTime,
            Reason = timeOff.Reason,
            IsApproved = timeOff.IsApproved
        };
    }
}
