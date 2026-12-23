using Healthcare.Application.DTOs.Common;
using Healthcare.Application.DTOs.Patients;
using Healthcare.Application.Features.Patients.DTOs;

namespace Healthcare.Application.Features.Patients.Services;

public interface IPatientService
{
    Task<IEnumerable<PatientResponseDto>> GetAllAsync();

    Task<PagedResponseDto<PatientResponseDto>> GetPagedAsync(
        int pageNumber,
        int pageSize);

    Task<PatientResponseDto?> GetByIdAsync(int patientId);

    Task<PatientResponseDto?> GetByUserIdAsync(int userId);

    Task<PatientResponseDto> CreateAsync(
        CreatePatientRequestDto request,
        int createdBy);

    Task<PatientResponseDto> CreateAccountAsync(
        CreatePatientAccountRequestDto request,
        int createdBy);

    Task<PatientResponseDto?> UpdateAsync(
        int patientId,
        CreatePatientRequestDto request);

    Task<bool> ExistsAsync(int patientId);
}