using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduVerseChat.Data;
using EduVerseChat.Models;

namespace EduVerseChat.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class HeadingController : ControllerBase
{
    private readonly AppDbContext _context;

    public HeadingController(AppDbContext context)
    {
        _context = context;
    }

    private int GetUserId() => int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateHeadingRequest req)
    {
        var userId = GetUserId();
        var isMember = await _context.WorkspaceMembers.AnyAsync(wm => wm.WorkspaceId == req.WorkspaceId && wm.UserId == userId);
        if (!isMember) return Forbid();

        var maxPos = await _context.Headings.Where(h => h.WorkspaceId == req.WorkspaceId).MaxAsync(h => (int?)h.Position) ?? 0;

        var heading = new Heading
        {
            Title = req.Title,
            WorkspaceId = req.WorkspaceId,
            Position = maxPos + 1,
            CreatedAt = DateTime.UtcNow
        };

        _context.Headings.Add(heading);
        await _context.SaveChangesAsync();

        return Ok(heading);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateHeadingRequest req)
    {
        var heading = await _context.Headings.FindAsync(id);
        if (heading == null) return NotFound();

        heading.Title = req.Title;
        await _context.SaveChangesAsync();
        return Ok(heading);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var heading = await _context.Headings.Include(h => h.Cards).FirstOrDefaultAsync(h => h.Id == id);
        if (heading == null) return NotFound();

        _context.Cards.RemoveRange(heading.Cards);
        _context.Headings.Remove(heading);
        await _context.SaveChangesAsync();
        return Ok(new { success = true });
    }
}

public class CreateHeadingRequest
{
    public string Title { get; set; } = string.Empty;
    public int WorkspaceId { get; set; }
}

public class UpdateHeadingRequest
{
    public string Title { get; set; } = string.Empty;
}
