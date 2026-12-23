
using Healthcare.Application.DTOs.Patients;
using Healthcare.Domain.Entities;

namespace Healthcare.Application.Mappings;

public static class PatientMapping
{
    // Convert request DTO into Patient entity.
    public static Patient ToEntity(
        this CreatePatientRequestDto dto,
        int createdBy)
    {
        return new Patient
        {
            UserId = dto.UserId,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            BloodGroup = dto.BloodGroup,
            Phone = dto.Phone,
            Email = dto.Email,
            Address = dto.Address,
            CreatedBy = createdBy,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    // Convert Patient entity into response DTO.
    public static PatientResponseDto ToResponseDto(
        this Patient patient)
    {
        return new PatientResponseDto
        {
            PatientId = patient.PatientId,
            UserId = patient.UserId,
            FirstName = patient.FirstName,
            LastName = patient.LastName,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender,
            BloodGroup = patient.BloodGroup,
            Phone = patient.Phone,
            Email = patient.Email,
            Address = patient.Address,
            IsActive = patient.IsActive
        };
    }
}
