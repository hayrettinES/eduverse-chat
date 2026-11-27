using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduVerseChat.Data;
using EduVerseChat.Models;

namespace EduVerseChat.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CardController : ControllerBase
{
    private readonly AppDbContext _context;

    public CardController(AppDbContext context)
    {
        _context = context;
    }

    private int GetUserId() => int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCardRequest req)
    {
        var heading = await _context.Headings.FindAsync(req.HeadingId);
        if (heading == null) return NotFound("Başlık bulunamadı");

        var userId = GetUserId();
        var isMember = await _context.WorkspaceMembers.AnyAsync(wm => wm.WorkspaceId == heading.WorkspaceId && wm.UserId == userId);
        if (!isMember) return Forbid();

        var maxPos = await _context.Cards.Where(c => c.HeadingId == req.HeadingId).MaxAsync(c => (int?)c.Position) ?? 0;

        var card = new Card
        {
            Title = req.Title,
            Description = req.Description,
            HeadingId = req.HeadingId,
            Position = maxPos + 1,
            CreatedAt = DateTime.UtcNow
        };

        _context.Cards.Add(card);
        await _context.SaveChangesAsync();

        return Ok(card);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCardRequest req)
    {
        var card = await _context.Cards.FindAsync(id);
        if (card == null) return NotFound();

        card.Title = req.Title;
        card.Description = req.Description;
        await _context.SaveChangesAsync();
        return Ok(card);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var card = await _context.Cards.FindAsync(id);
        if (card == null) return NotFound();

        _context.Cards.Remove(card);
        await _context.SaveChangesAsync();
        return Ok(new { success = true });
    }
}

public class CreateCardRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int HeadingId { get; set; }
}

public class UpdateCardRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}
