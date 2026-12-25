
using Healthcare.Application.Features.Appointments.DTOs;
using Healthcare.Application.Features.Appointments.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(
        IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    // BOOK APPOINTMENT
    [HttpPost("book")]
    [Authorize(Roles = "Patient,ClinicalStaff")]
    public async Task<IActionResult> BookAppointment(
        [FromBody] CreateAppointmentRequestDto request)
    {
        try
        {
            int userId = GetCurrentUserId();
            string userRole = GetCurrentUserRole();

            var result = await _appointmentService.BookAppointmentAsync(
                userId,
                userRole,
                request);

            return CreatedAtAction(
                nameof(GetAppointmentById),
                new { appointmentId = result.AppointmentId },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // PATIENT APPOINTMENTS
    [HttpGet("my-appointments")]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> GetMyAppointments()
    {
        try
        {
            var result = await _appointmentService.GetMyAppointmentsAsync(
                GetCurrentUserId());

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // PROVIDER APPOINTMENTS
    [HttpGet("provider-appointments")]
    [Authorize(Roles = "Provider")]
    public async Task<IActionResult> GetProviderAppointments()
    {
        try
        {
            var result =
                await _appointmentService.GetProviderAppointmentsAsync(
                    GetCurrentUserId());

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // PAGED APPOINTMENTS - ADMIN AND CLINICAL STAFF
    [HttpGet("paged")]
    [Authorize(Roles = "Admin,ClinicalStaff")]
    public async Task<IActionResult> GetPagedAppointments(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var result = await _appointmentService.GetPagedAsync(
                pageNumber,
                pageSize);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET APPOINTMENT BY ID
    [HttpGet("{appointmentId:int}")]
    [Authorize(Roles = "Admin,ClinicalStaff")]
    public async Task<IActionResult> GetAppointmentById(
        int appointmentId)
    {
        var result = await _appointmentService.GetByIdAsync(appointmentId);

        if (result == null)
            return NotFound(new { message = "Appointment not found." });

        return Ok(result);
    }

    // GET AVAILABLE SLOTS
    [HttpGet("available-slots")]
    [Authorize(Roles = "Patient,ClinicalStaff,Admin")]
    public async Task<IActionResult> GetAvailableSlots(
        [FromQuery] int providerId,
        [FromQuery] DateOnly date,
        [FromQuery] int? excludeAppointmentId = null)
    {
        try
        {
            var slots = await _appointmentService.GetAvailableSlotsAsync(
                providerId,
                date,
                excludeAppointmentId);

            return Ok(slots);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // CANCEL APPOINTMENT
    [HttpPut("{appointmentId:int}/cancel")]
    [Authorize(Roles = "Patient,ClinicalStaff,Admin")]
    public async Task<IActionResult> CancelAppointment(
        int appointmentId,
        [FromBody] CancelAppointmentRequestDto request)
    {
        try
        {
            await _appointmentService.CancelAppointmentAsync(
                appointmentId,
                GetCurrentUserId(),
                GetCurrentUserRole(),
                request);

            return Ok(new
            {
                message = "Appointment cancelled successfully."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // RESCHEDULE APPOINTMENT
    [HttpPut("{appointmentId:int}/reschedule")]
    [Authorize(Roles = "Patient,ClinicalStaff,Admin")]
    public async Task<IActionResult> RescheduleAppointment(
        int appointmentId,
        [FromBody] RescheduleAppointmentRequestDto request)
    {
        try
        {
            int userId = GetCurrentUserId();
            string userRole = GetCurrentUserRole();

            var result = await _appointmentService.RescheduleAppointmentAsync(
                appointmentId,
                userId,
                userRole,
                request);

            return Ok(new
            {
                success = true,
                message = "Appointment rescheduled successfully.",
                data = result
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                success = false,
                message = ex.Message
            });
        }
    }

    // COMPLETE APPOINTMENT - PROVIDER ONLY
    [HttpPut("{appointmentId:int}/complete")]
    [Authorize(Roles = "Provider")]
    public async Task<IActionResult> CompleteAppointment(
        int appointmentId)
    {
        try
        {
            await _appointmentService.CompleteAppointmentAsync(
                appointmentId,
                GetCurrentUserId());

            return Ok(new
            {
                success = true,
                message = "Appointment completed successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // CURRENT USER ID
    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int parsedUserId))
            throw new UnauthorizedAccessException("Invalid user token.");

        return parsedUserId;
    }

    // CURRENT USER ROLE
    private string GetCurrentUserRole()
    {
        return User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
    }
}
