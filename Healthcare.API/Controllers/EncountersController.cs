
using System.Security.Claims;
using Healthcare.Application.Features.Encounters.DTOs;
using Healthcare.Application.Features.Encounters.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EncountersController : ControllerBase
{
    private readonly IEncounterService _encounterService;

    public EncountersController(IEncounterService encounterService)
    {
        _encounterService = encounterService;
    }

    // POST: api/Encounters
    // Provider creates an encounter
    [HttpPost]
    [Authorize(Roles = "Provider")]
    public async Task<IActionResult> CreateEncounter(
        [FromBody] CreateEncounterRequestDto request)
    {
        try
        {
            var userId = GetCurrentUserId();

            var result = await _encounterService
                .CreateEncounterAsync(userId, request);

            return CreatedAtAction(
                nameof(GetById),
                new { encounterId = result.EncounterId },
                result);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/Encounters/5
    // Admin, Provider or Patient can view an encounter
    [HttpGet("{encounterId:int}")]
    [Authorize(Roles = "Admin,Provider,Patient")]
    public async Task<IActionResult> GetById(int encounterId)
    {
        try
        {
            var userId = GetCurrentUserId();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var result = await _encounterService.GetByIdAsync(
                encounterId,
                userId,
                role);

            if (result == null)
                return NotFound(new { message = "Encounter not found." });

            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/Encounters/my-encounters
    // Patient or Provider views their own encounters
    [HttpGet("my-encounters")]
    [Authorize(Roles = "Provider,Patient")]
    public async Task<IActionResult> GetMyEncounters()
    {
        try
        {
            var userId = GetCurrentUserId();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var result = await _encounterService
                .GetMyEncountersAsync(userId, role);

            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/Encounters/paged?pageNumber=1&pageSize=10
    // Admin: all encounters
    // Provider: only their own encounters
    // Patient: only their own encounters
    [HttpGet("paged")]
    [Authorize(Roles = "Admin,Provider,Patient")]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var userId = GetCurrentUserId();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var result = await _encounterService.GetPagedAsync(
                userId,
                role,
                pageNumber,
                pageSize);

            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/Encounters/5
    // Assigned Provider updates an encounter
    [HttpPut("{encounterId:int}")]
    [Authorize(Roles = "Provider")]
    public async Task<IActionResult> UpdateEncounter(
        int encounterId,
        [FromBody] UpdateEncounterRequestDto request)
    {
        try
        {
            var userId = GetCurrentUserId();

            var result = await _encounterService.UpdateEncounterAsync(
                encounterId,
                userId,
                request);

            return Ok(new
            {
                message = "Encounter updated successfully.",
                data = result
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET CURRENT USER ID FROM JWT
    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var parsedUserId))
            throw new InvalidOperationException(
                "Invalid or missing user ID in token.");

        return parsedUserId;
    }
}
