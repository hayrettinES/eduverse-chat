using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduVerseChat.Data;
using EduVerseChat.Models;

namespace EduVerseChat.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly AppDbContext _context;

    public ChatController(AppDbContext context)
    {
        _context = context;
    }

    private int GetUserId() => int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

    [HttpGet("{workspaceId}")]
    public async Task<IActionResult> GetMessages(int workspaceId, [FromQuery] int page = 1)
    {
        var userId = GetUserId();
        var isMember = await _context.WorkspaceMembers.AnyAsync(wm => wm.WorkspaceId == workspaceId && wm.UserId == userId);
        if (!isMember) return Forbid();

        var messages = await _context.Messages
            .Where(m => m.WorkspaceId == workspaceId)
            .Include(m => m.User)
            .OrderBy(m => m.CreatedAt)
            .Skip((page - 1) * 100)
            .Take(100)
            .Select(m => new
            {
                m.Id,
                m.Content,
                Username = m.User.Username,
                m.UserId,
                CreatedAt = m.CreatedAt.ToString("HH:mm")
            })
            .ToListAsync();

        return Ok(messages);
    }
}
