
namespace Healthcare.Application.Features.Encounters.DTOs;

public class EncounterResponseDto
{
    public int EncounterId { get; set; }

    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    public int ProviderId { get; set; }

    public string ProviderName { get; set; } = string.Empty;

    public string Symptoms { get; set; } = string.Empty;

    public string Diagnosis { get; set; } = string.Empty;

    public string ClinicalNotes { get; set; } = string.Empty;

    public string TreatmentPlan { get; set; } = string.Empty;

    public DateTime? FollowUpDate { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
