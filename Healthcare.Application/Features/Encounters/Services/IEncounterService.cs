
using Healthcare.Application.Features.Encounters.DTOs;
using Healthcare.Application.DTOs.Common;

namespace Healthcare.Application.Features.Encounters.Services;

public interface IEncounterService
{
    Task<EncounterResponseDto> CreateEncounterAsync(
        int currentUserId,
        CreateEncounterRequestDto request);

    Task<EncounterResponseDto?> GetByIdAsync(
        int encounterId,
        int currentUserId,
        string currentUserRole);

    Task<IEnumerable<EncounterResponseDto>> GetMyEncountersAsync(
        int currentUserId,
        string currentUserRole);

    Task<PagedResponseDto<EncounterResponseDto>> GetPagedAsync(
        int currentUserId,
        string currentUserRole,
        int pageNumber,
        int pageSize);

    Task<EncounterResponseDto> UpdateEncounterAsync(
        int encounterId,
        int currentUserId,
        UpdateEncounterRequestDto request);
}
