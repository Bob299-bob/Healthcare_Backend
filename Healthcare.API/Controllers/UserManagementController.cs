
using System.Security.Claims;
using Healthcare.Application.Features.UserManagement.DTOs;
using Healthcare.Application.Features.UserManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UserManagementController : ControllerBase
{
    private readonly IUserManagementService _userManagementService;

    public UserManagementController(
        IUserManagementService userManagementService)
    {
        _userManagementService = userManagementService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userManagementService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpGet("paged")]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var result = await _userManagementService.GetPagedAsync(
                pageNumber, pageSize);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{userId:int}")]
    public async Task<IActionResult> GetUserById(int userId)
    {
        try
        {
            var user = await _userManagementService.GetUserByIdAsync(userId);

            if (user == null)
                return NotFound(new { message = "User not found." });

            return Ok(user);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // UPDATE USER DETAILS
    [HttpPut("{userId:int}")]
    public async Task<IActionResult> UpdateUser(
        int userId,
        [FromBody] UpdateUserRequestDto request)
    {
        try
        {
            var result = await _userManagementService.UpdateUserAsync(
                userId, request);

            if (result == null)
                return NotFound(new { message = "User not found." });

            return Ok(new
            {
                message = "User details updated successfully.",
                user = result
            });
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

    // ACTIVATE / DEACTIVATE USER
    [HttpPut("{userId:int}/status")]
    public async Task<IActionResult> UpdateUserStatus(
        int userId,
        [FromQuery] bool isActive)
    {
        try
        {
            var adminIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(adminIdValue, out int currentAdminId))
                return Unauthorized(new { message = "Invalid admin identity." });

            var result = await _userManagementService.UpdateUserStatusAsync(
                userId, currentAdminId, isActive);

            if (result == null)
                return NotFound(new { message = "User not found." });

            return Ok(new
            {
                message = isActive
                    ? "User account activated successfully."
                    : "User account deactivated successfully.",
                user = result
            });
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
}
