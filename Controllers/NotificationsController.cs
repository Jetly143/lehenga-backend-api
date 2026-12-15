using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rent_Lehenga_Project.Data;

namespace Rent_Lehenga_Project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly AppDbContext _context;

    public NotificationsController(AppDbContext context)
    {
        _context = context;
    }

    private long? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !long.TryParse(userIdClaim, out var userId))
            return null;
        return userId;
    }

    [HttpGet]
    public async Task<IActionResult> GetNotifications([FromQuery] long? userId)
    {
        var targetUserId = GetCurrentUserId() ?? userId;
        if (!targetUserId.HasValue)
        {
            return Ok(new { unreadCount = 0, notifications = Array.Empty<object>() });
        }

        var list = await _context.Notifications
            .Where(n => n.UserId == targetUserId.Value)
            .OrderByDescending(n => n.CreatedAt)
            .Take(30)
            .ToListAsync();

        var unreadCount = list.Count(n => !n.IsRead);

        return Ok(new
        {
            unreadCount,
            notifications = list.Select(n => new
            {
                n.Id,
                n.UserId,
                n.Type,
                n.Message,
                n.IsRead,
                n.CreatedAt
            })
        });
    }

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkRead(long id)
    {
        var notif = await _context.Notifications.FindAsync(id);
        if (notif == null)
            return NotFound(new { message = "Notification not found." });

        notif.IsRead = true;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Notification marked as read." });
    }

    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllRead([FromQuery] long? userId)
    {
        var targetUserId = GetCurrentUserId() ?? userId;
        if (!targetUserId.HasValue)
            return Ok(new { updated = 0 });

        var unread = await _context.Notifications
            .Where(n => n.UserId == targetUserId.Value && !n.IsRead)
            .ToListAsync();

        foreach (var n in unread)
        {
            n.IsRead = true;
        }
        await _context.SaveChangesAsync();

        return Ok(new { updated = unread.Count });
    }
}
