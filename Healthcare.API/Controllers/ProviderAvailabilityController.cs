
using Healthcare.Application.Features.Providers.DTOs;
using Healthcare.Application.Features.Providers.Services;
using Healthcare.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProviderAvailabilityController : ControllerBase
{
    private readonly IProviderAvailabilityService _service;
    private readonly IProviderRepository _providerRepository;

    public ProviderAvailabilityController(
        IProviderAvailabilityService service,
        IProviderRepository providerRepository)
    {
        _service = service;
        _providerRepository = providerRepository;
    }

    // GET: api/ProviderAvailability/provider/1
    // Admin and ClinicalStaff can view any provider's schedule.
    [HttpGet("provider/{providerId:int}")]
    [Authorize(Roles = "Admin,ClinicalStaff")]
    public async Task<IActionResult> GetAvailability(int providerId)
    {
        if (providerId <= 0)
            return BadRequest("Invalid ProviderId.");

        var result = await _service.GetAvailabilityAsync(providerId);

        return Ok(result);
    }

    // GET: api/ProviderAvailability/my-schedule
    // Provider can view their own schedule.
    [HttpGet("my-schedule")]
    [Authorize(Roles = "Provider")]
    public async Task<IActionResult> GetMySchedule()
    {
        int userId = GetCurrentUserId();

        var provider =
            await _providerRepository.GetByUserIdAsync(userId);

        if (provider == null)
            return NotFound("Provider profile not found.");

        var result =
            await _service.GetAvailabilityAsync(provider.ProviderId);

        return Ok(result);
    }

    // POST: api/ProviderAvailability
    // Admin creates a provider's weekly schedule.
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateAvailability(
        [FromBody] CreateProviderAvailabilityRequestDto request)
    {
        try
        {
            var result =
                await _service.CreateAvailabilityAsync(request);

            return CreatedAtAction(
                nameof(GetAvailability),
                new { providerId = result.ProviderId },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // PUT: api/ProviderAvailability/1
    // Admin updates weekly availability.
    [HttpPut("{availabilityId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateAvailability(
        int availabilityId,
        [FromBody] CreateProviderAvailabilityRequestDto request)
    {
        try
        {
            await _service.UpdateAvailabilityAsync(
                availabilityId,
                request);

            return Ok("Provider availability updated successfully.");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // GET: api/ProviderAvailability/provider/1/time-off
    [HttpGet("provider/{providerId:int}/time-off")]
    [Authorize(Roles = "Admin,ClinicalStaff")]
    public async Task<IActionResult> GetTimeOff(int providerId)
    {
        if (providerId <= 0)
            return BadRequest("Invalid ProviderId.");

        var result = await _service.GetTimeOffAsync(providerId);

        return Ok(result);
    }

    // GET: api/ProviderAvailability/my-time-off
    [HttpGet("my-time-off")]
    [Authorize(Roles = "Provider")]
    public async Task<IActionResult> GetMyTimeOff()
    {
        int userId = GetCurrentUserId();

        var provider =
            await _providerRepository.GetByUserIdAsync(userId);

        if (provider == null)
            return NotFound("Provider profile not found.");

        var result =
            await _service.GetTimeOffAsync(provider.ProviderId);

        return Ok(result);
    }

    // POST: api/ProviderAvailability/my-time-off
    // Provider submits their own time-off request.
    [HttpPost("my-time-off")]
    [Authorize(Roles = "Provider")]
    public async Task<IActionResult> CreateTimeOff(
        [FromBody] CreateProviderTimeOffRequestDto request)
    {
        try
        {
            int userId = GetCurrentUserId();

            var provider =
                await _providerRepository.GetByUserIdAsync(userId);

            if (provider == null)
                return NotFound("Provider profile not found.");

            var result = await _service.CreateTimeOffAsync(
                provider.ProviderId,
                request);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // PUT: api/ProviderAvailability/time-off/1/review?isApproved=true
    // Admin approves or rejects a time-off request.
    [HttpPut("time-off/{timeOffId:int}/review")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ReviewTimeOff(
        int timeOffId,
        [FromQuery] bool isApproved)
    {
        try
        {
            await _service.ReviewTimeOffAsync(
                timeOffId,
                isApproved);

            string message = isApproved
                ? "Time-off request approved successfully."
                : "Time-off request rejected successfully.";

            return Ok(message);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // Extract authenticated user's ID from JWT.
    private int GetCurrentUserId()
    {
        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int id))
            throw new UnauthorizedAccessException(
                "Invalid user token.");

        return id;
    }
}
