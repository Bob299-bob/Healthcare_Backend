
using Healthcare.Application.Features.ClinicalStaff.DTOs;
using Healthcare.Application.Features.ClinicalStaff.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClinicalStaffController : ControllerBase
{
    private readonly IClinicalStaffService _staffService;

    public ClinicalStaffController(IClinicalStaffService staffService)
    {
        _staffService = staffService;
    }

    // GET: api/ClinicalStaff
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var staff = await _staffService.GetAllAsync();

        return Ok(staff);
    }

    // GET: api/ClinicalStaff/5
    [HttpGet("{staffId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetById(int staffId)
    {
        var staff = await _staffService.GetByIdAsync(staffId);

        if (staff == null)
        {
            return NotFound(new
            {
                message = "Clinical staff not found."
            });
        }

        return Ok(staff);
    }

    // GET: api/ClinicalStaff/my-profile
    [HttpGet("my-profile")]
    [Authorize(Roles = "ClinicalStaff")]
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

        var staff = await _staffService.GetByUserIdAsync(userId);

        if (staff == null)
        {
            return NotFound(new
            {
                message = "Clinical staff profile not found."
            });
        }

        return Ok(staff);
    }

    // POST: api/ClinicalStaff/register
    // Only Admin can create Clinical Staff accounts.
    // Maximum 3 requests per minute.
    [HttpPost("register")]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting("RegistrationPolicy")]
    public async Task<IActionResult> Create(
        [FromBody] CreateClinicalStaffAccountRequestDto request)
    {
        try
        {
            var staff = await _staffService.CreateAccountAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { staffId = staff.StaffId },
                staff);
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
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetPaged(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
    {
        var result = await _staffService.GetPagedAsync(
            pageNumber,
            pageSize);

        return Ok(result);
    }
}
