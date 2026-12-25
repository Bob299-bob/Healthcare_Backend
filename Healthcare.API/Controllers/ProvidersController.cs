
using Healthcare.Application.Features.Providers.DTOs;
using Healthcare.Application.Features.Providers.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProvidersController : ControllerBase
{
    private readonly IProviderService _providerService;

    public ProvidersController(IProviderService providerService)
    {
        _providerService = providerService;
    }

    // GET: api/Providers
    [HttpGet]
    [Authorize(Roles = "Admin,ClinicalStaff,Patient")]
    public async Task<IActionResult> GetAll()
    {
        var providers = await _providerService.GetAllAsync();

        return Ok(providers);
    }

    // GET: api/Providers/5
    [HttpGet("{providerId:int}")]
    [Authorize(Roles = "Admin,ClinicalStaff,Patient")]
    public async Task<IActionResult> GetById(int providerId)
    {
        var provider = await _providerService.GetByIdAsync(providerId);

        if (provider == null)
        {
            return NotFound(new
            {
                message = "Provider not found."
            });
        }

        return Ok(provider);
    }

    // GET: api/Providers/my-profile
    [HttpGet("my-profile")]
    [Authorize(Roles = "Provider")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
        {
            return Unauthorized(new
            {
                message = "Invalid user information in token."
            });
        }

        var provider = await _providerService.GetByUserIdAsync(userId);

        if (provider == null)
        {
            return NotFound(new
            {
                message = "Provider profile not found."
            });
        }

        return Ok(provider);
    }

    // POST: api/Providers/register
    // Only Admin can create provider accounts.
    // Maximum 3 requests per minute.
    [HttpPost("register")]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting("RegistrationPolicy")]
    public async Task<IActionResult> Create(
        [FromBody] CreateProviderAccountRequestDto request)
    {
        try
        {
            var provider = await _providerService.CreateAccountAsync(
                request);

            return CreatedAtAction(
                nameof(GetById),
                new { providerId = provider.ProviderId },
                provider);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
            when (ex.Message == "Email already exists.")
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }
    [HttpGet("paged")]
    [Authorize(Roles = "Admin,ClinicalStaff")]
    public async Task<IActionResult> GetPaged(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
    {
        var result = await _providerService.GetPagedAsync(
            pageNumber,
            pageSize);

        return Ok(result);
    }
}
