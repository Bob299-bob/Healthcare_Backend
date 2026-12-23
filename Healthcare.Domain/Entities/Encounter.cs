namespace Healthcare.Domain.Entities;

public class Encounter
{
    public int EncounterId { get; set; }

    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public int ProviderId { get; set; }

    public DateTime EncounterDate { get; set; }

    public string? Symptoms { get; set; }

    public string? Diagnosis { get; set; }

    public string? ClinicalNotes { get; set; }

    public string? TreatmentPlan { get; set; }

    public DateTime? FollowUpDate { get; set; }

    public string Status { get; set; } = "InProgress";

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }


    // Navigation Properties

    public Appointment Appointment { get; set; } = null!;

    public Patient Patient { get; set; } = null!;

    public Provider Provider { get; set; } = null!;
}