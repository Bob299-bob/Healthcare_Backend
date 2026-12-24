
using Healthcare.Application.Features.Patients.DTOs;
using Healthcare.Application.Features.Patients.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    // GET: api/Patients
    [HttpGet]
    [Authorize(Roles = "Admin,ClinicalStaff")]
    public async Task<IActionResult> GetAll()
    {
        var patients = await _patientService.GetAllAsync();

        return Ok(patients);
    }

    // GET: api/Patients/5
    [HttpGet("{patientId:int}")]
    [Authorize(Roles = "Admin,ClinicalStaff")]
    public async Task<IActionResult> GetById(int patientId)
    {
        var patient = await _patientService.GetByIdAsync(patientId);

        if (patient == null)
        {
            return NotFound(new
            {
                message = "Patient not found."
            });
        }

        return Ok(patient);
    }

    // GET: api/Patients/my-profile
    [HttpGet("my-profile")]
    [Authorize(Roles = "Patient")]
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

        var patient = await _patientService.GetByUserIdAsync(userId);

        if (patient == null)
        {
            return NotFound(new
            {
                message = "Patient profile not found."
            });
        }

        return Ok(patient);
    }

    // POST: api/Patients/register
    // ClinicalStaff can register patients.
    // Maximum 3 requests per minute.
    [HttpPost("register")]
    [Authorize(Roles = "Admin,ClinicalStaff")]
    [EnableRateLimiting("RegistrationPolicy")]
    public async Task<IActionResult> RegisterPatient(
        [FromBody] CreatePatientAccountRequestDto request)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int createdBy))
        {
            return Unauthorized(new
            {
                message = "Invalid user information in token."
            });
        }

        try
        {
            var patient = await _patientService.CreateAccountAsync(
                request,
                createdBy);

            return CreatedAtAction(
                nameof(GetById),
                new { patientId = patient.PatientId },
                patient);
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
        var result = await _patientService.GetPagedAsync(
            pageNumber,
            pageSize);

        return Ok(result);
    }
}
