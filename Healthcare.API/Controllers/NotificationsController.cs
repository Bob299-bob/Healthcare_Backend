
using Healthcare.Application.Features.Notifications.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(
        INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    // GET: api/Notifications/my-notifications
    [HttpGet("my-notifications")]
    public async Task<IActionResult> GetMyNotifications()
    {
        if (!TryGetCurrentUserId(out int userId))
            return Unauthorized();

        var notifications =
            await _notificationService.GetMyNotificationsAsync(userId);

        return Ok(notifications);
    }

    // GET: api/Notifications/unread
    [HttpGet("unread")]
    public async Task<IActionResult> GetUnreadNotifications()
    {
        if (!TryGetCurrentUserId(out int userId))
            return Unauthorized();

        var notifications =
            await _notificationService.GetUnreadNotificationsAsync(userId);

        return Ok(notifications);
    }

    // GET: api/Notifications/paged?pageNumber=1&pageSize=10
    [HttpGet("paged")]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        if (!TryGetCurrentUserId(out int userId))
            return Unauthorized();

        try
        {
            var result = await _notificationService.GetPagedAsync(
                userId,
                pageNumber,
                pageSize);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    // PUT: api/Notifications/{notificationId}/mark-as-read
    [HttpPut("{notificationId:int}/mark-as-read")]
    public async Task<IActionResult> MarkAsRead(int notificationId)
    {
        if (!TryGetCurrentUserId(out int userId))
            return Unauthorized();

        if (notificationId <= 0)
        {
            return BadRequest(new
            {
                message = "Invalid notification ID."
            });
        }

        try
        {
            await _notificationService.MarkAsReadAsync(
                notificationId,
                userId);

            return Ok(new
            {
                message = "Notification marked as read successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new
            {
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
                message = ex.Message
            });
        }
    }

    // GET CURRENT LOGGED-IN USER ID FROM JWT
    private bool TryGetCurrentUserId(out int userId)
    {
        userId = 0;

        var userIdClaim =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(userIdClaim, out userId) && userId > 0;
    }
}
