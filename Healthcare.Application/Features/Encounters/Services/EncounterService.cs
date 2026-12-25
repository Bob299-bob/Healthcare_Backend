
using Healthcare.Application.DTOs.Common;
using Healthcare.Application.Features.Encounters.DTOs;
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Domain.Entities;
using Healthcare.Domain.Enums;

namespace Healthcare.Application.Features.Encounters.Services;

public class EncounterService : IEncounterService
{
    private readonly IEncounterRepository _encounterRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IProviderRepository _providerRepository;

    public EncounterService(
        IEncounterRepository encounterRepository,
        IAppointmentRepository appointmentRepository,
        IPatientRepository patientRepository,
        IProviderRepository providerRepository)
    {
        _encounterRepository = encounterRepository;
        _appointmentRepository = appointmentRepository;
        _patientRepository = patientRepository;
        _providerRepository = providerRepository;
    }

    // CREATE ENCOUNTER
    public async Task<EncounterResponseDto> CreateEncounterAsync(
        int currentUserId,
        CreateEncounterRequestDto request)
    {
        if (currentUserId <= 0)
            throw new InvalidOperationException("Invalid user.");

        if (request.AppointmentId <= 0)
            throw new InvalidOperationException(
                "Valid AppointmentId is required.");

        if (string.IsNullOrWhiteSpace(request.Symptoms))
            throw new InvalidOperationException("Symptoms are required.");

        if (string.IsNullOrWhiteSpace(request.Diagnosis))
            throw new InvalidOperationException("Diagnosis is required.");

        if (string.IsNullOrWhiteSpace(request.ClinicalNotes))
            throw new InvalidOperationException("Clinical notes are required.");

        if (string.IsNullOrWhiteSpace(request.TreatmentPlan))
            throw new InvalidOperationException("Treatment plan is required.");

        if (request.FollowUpDate.HasValue &&
            request.FollowUpDate.Value.Date < DateTime.UtcNow.Date)
        {
            throw new InvalidOperationException(
                "Follow-up date cannot be in the past.");
        }

        var provider = await _providerRepository
            .GetByUserIdAsync(currentUserId);

        if (provider == null)
            throw new InvalidOperationException(
                "Provider profile not found.");

        var appointment = await _appointmentRepository
            .GetByIdAsync(request.AppointmentId);

        if (appointment == null)
            throw new InvalidOperationException(
                "Appointment not found.");

        if (appointment.ProviderId != provider.ProviderId)
            throw new UnauthorizedAccessException(
                "You are not authorized to create an encounter for this appointment.");

        // Encounter can only be created after appointment completion.
        if (appointment.Status != AppointmentStatus.Completed)
        {
            throw new InvalidOperationException(
                "Encounter can only be created for completed appointments.");
        }

        var existingEncounter = await _encounterRepository
            .GetByAppointmentIdAsync(request.AppointmentId);

        if (existingEncounter != null)
            throw new InvalidOperationException(
                "An encounter already exists for this appointment.");

        var encounter = new Encounter
        {
            AppointmentId = appointment.AppointmentId,
            PatientId = appointment.PatientId,
            ProviderId = appointment.ProviderId,

            EncounterDate = DateTime.UtcNow,

            Symptoms = request.Symptoms.Trim(),
            Diagnosis = request.Diagnosis.Trim(),
            ClinicalNotes = request.ClinicalNotes.Trim(),
            TreatmentPlan = request.TreatmentPlan.Trim(),

            FollowUpDate = request.FollowUpDate,

            Status = "InProgress",

            CreatedAt = DateTime.UtcNow,
            ModifiedAt = DateTime.UtcNow
        };

        await _encounterRepository.AddAsync(encounter);
        await _encounterRepository.SaveChangesAsync();

        var savedEncounter = await _encounterRepository
            .GetByAppointmentIdAsync(request.AppointmentId);

        if (savedEncounter == null)
            throw new InvalidOperationException(
                "Encounter was saved but could not be retrieved.");

        return MapToResponse(savedEncounter);
    }

    // GET ENCOUNTER BY ID
    public async Task<EncounterResponseDto?> GetByIdAsync(
        int encounterId,
        int currentUserId,
        string currentUserRole)
    {
        var encounter = await _encounterRepository
            .GetByIdAsync(encounterId);

        if (encounter == null)
            return null;

        if (currentUserRole == "Admin")
            return MapToResponse(encounter);

        if (currentUserRole == "Patient")
        {
            if (encounter.Patient.UserId != currentUserId)
                throw new UnauthorizedAccessException(
                    "You cannot access another patient's encounter.");

            return MapToResponse(encounter);
        }

        if (currentUserRole == "Provider")
        {
            if (encounter.Provider.UserId != currentUserId)
                throw new UnauthorizedAccessException(
                    "You cannot access another provider's encounter.");

            return MapToResponse(encounter);
        }

        throw new UnauthorizedAccessException(
            "You are not authorized to view this encounter.");
    }

    // GET MY ENCOUNTERS
    public async Task<IEnumerable<EncounterResponseDto>> GetMyEncountersAsync(
        int currentUserId,
        string currentUserRole)
    {
        IEnumerable<Encounter> encounters;

        if (currentUserRole == "Patient")
        {
            var patient = await _patientRepository
                .GetByUserIdAsync(currentUserId);

            if (patient == null)
                throw new InvalidOperationException(
                    "Patient profile not found.");

            encounters = await _encounterRepository
                .GetByPatientIdAsync(patient.PatientId);
        }
        else if (currentUserRole == "Provider")
        {
            var provider = await _providerRepository
                .GetByUserIdAsync(currentUserId);

            if (provider == null)
                throw new InvalidOperationException(
                    "Provider profile not found.");

            encounters = await _encounterRepository
                .GetByProviderIdAsync(provider.ProviderId);
        }
        else
        {
            throw new UnauthorizedAccessException(
                "Only Patients and Providers can access this endpoint.");
        }

        return encounters.Select(MapToResponse);
    }

    // GET PAGINATED ENCOUNTERS
    public async Task<PagedResponseDto<EncounterResponseDto>> GetPagedAsync(
        int currentUserId,
        string currentUserRole,
        int pageNumber,
        int pageSize)
    {
        if (currentUserId <= 0)
            throw new InvalidOperationException("Invalid user.");

        if (pageNumber < 1)
            throw new ArgumentException(
                "Page number must be at least 1.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException(
                "Page size must be between 1 and 100.");

        int? patientId = null;
        int? providerId = null;

        if (currentUserRole == "Patient")
        {
            var patient = await _patientRepository
                .GetByUserIdAsync(currentUserId);

            if (patient == null)
                throw new InvalidOperationException(
                    "Patient profile not found.");

            patientId = patient.PatientId;
        }
        else if (currentUserRole == "Provider")
        {
            var provider = await _providerRepository
                .GetByUserIdAsync(currentUserId);

            if (provider == null)
                throw new InvalidOperationException(
                    "Provider profile not found.");

            providerId = provider.ProviderId;
        }
        else if (currentUserRole != "Admin")
        {
            throw new UnauthorizedAccessException(
                "You are not authorized to access encounters.");
        }

        var result = await _encounterRepository.GetPagedAsync(
            patientId,
            providerId,
            pageNumber,
            pageSize);

        var totalPages = (int)Math.Ceiling(
            result.TotalCount / (double)pageSize);

        return new PagedResponseDto<EncounterResponseDto>
        {
            Items = result.Items.Select(MapToResponse).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = result.TotalCount,
            TotalPages = totalPages
        };
    }

    // UPDATE ENCOUNTER
    public async Task<EncounterResponseDto> UpdateEncounterAsync(
        int encounterId,
        int currentUserId,
        UpdateEncounterRequestDto request)
    {
        if (currentUserId <= 0)
            throw new InvalidOperationException("Invalid user.");

        if (encounterId <= 0)
            throw new InvalidOperationException("Invalid encounter ID.");

        if (string.IsNullOrWhiteSpace(request.Symptoms))
            throw new InvalidOperationException("Symptoms are required.");

        if (string.IsNullOrWhiteSpace(request.Diagnosis))
            throw new InvalidOperationException("Diagnosis are required.");

        if (string.IsNullOrWhiteSpace(request.ClinicalNotes))
            throw new InvalidOperationException("Clinical notes are required.");

        if (string.IsNullOrWhiteSpace(request.TreatmentPlan))
            throw new InvalidOperationException("Treatment plan is required.");

        if (request.FollowUpDate.HasValue &&
            request.FollowUpDate.Value.Date < DateTime.UtcNow.Date)
        {
            throw new InvalidOperationException(
                "Follow-up date cannot be in the past.");
        }

        if (request.Status != "InProgress" &&
            request.Status != "Completed")
        {
            throw new InvalidOperationException(
                "Status must be InProgress or Completed.");
        }

        var encounter = await _encounterRepository
            .GetByIdAsync(encounterId);

        if (encounter == null)
            throw new KeyNotFoundException("Encounter not found.");

        var provider = await _providerRepository
            .GetByUserIdAsync(currentUserId);

        if (provider == null)
            throw new InvalidOperationException(
                "Provider profile not found.");

        if (encounter.ProviderId != provider.ProviderId)
            throw new UnauthorizedAccessException(
                "You cannot update another provider's encounter.");

        if (encounter.Status.ToString() == "Completed")
            throw new InvalidOperationException(
                "Completed encounters cannot be modified.");

        encounter.Symptoms = request.Symptoms.Trim();
        encounter.Diagnosis = request.Diagnosis.Trim();
        encounter.ClinicalNotes = request.ClinicalNotes.Trim();
        encounter.TreatmentPlan = request.TreatmentPlan.Trim();
        encounter.FollowUpDate = request.FollowUpDate;
        encounter.Status = request.Status;
        encounter.ModifiedAt = DateTime.UtcNow;

        await _encounterRepository.UpdateAsync(encounter);
        await _encounterRepository.SaveChangesAsync();

        return MapToResponse(encounter);
    }

    // MAP ENTITY TO RESPONSE DTO
    private static EncounterResponseDto MapToResponse(
        Encounter encounter)
    {
        return new EncounterResponseDto
        {
            EncounterId = encounter.EncounterId,
            AppointmentId = encounter.AppointmentId,

            PatientId = encounter.PatientId,
            PatientName = encounter.Patient?.User?.FullName
                          ?? string.Empty,

            ProviderId = encounter.ProviderId,
            ProviderName = encounter.Provider?.User?.FullName
                           ?? string.Empty,

            Symptoms = encounter.Symptoms,
            Diagnosis = encounter.Diagnosis,
            ClinicalNotes = encounter.ClinicalNotes,
            TreatmentPlan = encounter.TreatmentPlan,

            FollowUpDate = encounter.FollowUpDate,
            Status = encounter.Status.ToString(),
            CreatedAt = encounter.CreatedAt
        };
    }
}
