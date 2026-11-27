using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduVerseChat.Data;
using EduVerseChat.Models;

namespace EduVerseChat.Controllers;

[Authorize]
public class WorkspaceController : Controller
{
    private readonly AppDbContext _context;

    public WorkspaceController(AppDbContext context)
    {
        _context = context;
    }

    private int GetUserId() => int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        var workspaces = await _context.WorkspaceMembers
            .Where(wm => wm.UserId == userId)
            .Include(wm => wm.Workspace)
                .ThenInclude(w => w.Owner)
            .Include(wm => wm.Workspace)
                .ThenInclude(w => w.Members)
                    .ThenInclude(m => m.User)
            .Select(wm => wm.Workspace)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();

        return View(workspaces);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError("Name", "Workspace adı gerekli");
            return View();
        }

        var workspace = new Workspace
        {
            Name = name,
            OwnerId = GetUserId(),
            InviteCode = Guid.NewGuid().ToString("N")[..8].ToUpper(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Workspaces.Add(workspace);
        await _context.SaveChangesAsync();

        var member = new WorkspaceMember
        {
            WorkspaceId = workspace.Id,
            UserId = GetUserId(),
            Role = "owner",
            JoinedAt = DateTime.UtcNow
        };

        _context.WorkspaceMembers.Add(member);
        await _context.SaveChangesAsync();

        return RedirectToAction("Board", new { id = workspace.Id });
    }

    public async Task<IActionResult> Board(int id)
    {
        var userId = GetUserId();
        var isMember = await _context.WorkspaceMembers.AnyAsync(wm => wm.WorkspaceId == id && wm.UserId == userId);
        if (!isMember) return Forbid();

        var workspace = await _context.Workspaces
            .Include(w => w.Members)
                .ThenInclude(m => m.User)
            .Include(w => w.Headings)
                .ThenInclude(h => h.Cards)
                    .ThenInclude(c => c.AssignedTo)
            .Include(w => w.Owner)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (workspace == null) return NotFound();

        workspace.Headings = workspace.Headings.OrderBy(h => h.Position).ToList();
        foreach (var heading in workspace.Headings)
        {
            heading.Cards = heading.Cards.OrderBy(c => c.Position).ToList();
        }

        return View(workspace);
    }

    [HttpGet]
    public IActionResult Join()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Join(string inviteCode)
    {
        if (string.IsNullOrWhiteSpace(inviteCode))
        {
            ModelState.AddModelError("InviteCode", "Davet kodu gerekli");
            return View();
        }

        var workspace = await _context.Workspaces.FirstOrDefaultAsync(w => w.InviteCode == inviteCode);
        if (workspace == null)
        {
            ModelState.AddModelError("InviteCode", "Geçersiz davet kodu");
            return View();
        }

        var userId = GetUserId();
        var isAlreadyMember = await _context.WorkspaceMembers.AnyAsync(wm => wm.WorkspaceId == workspace.Id && wm.UserId == userId);
        if (isAlreadyMember)
        {
            return RedirectToAction("Board", new { id = workspace.Id });
        }

        _context.WorkspaceMembers.Add(new WorkspaceMember
        {
            WorkspaceId = workspace.Id,
            UserId = userId,
            Role = "member",
            JoinedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        return RedirectToAction("Board", new { id = workspace.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Invite(int id)
    {
        var workspace = await _context.Workspaces.FindAsync(id);
        if (workspace == null) return NotFound();
        return View(workspace);
    }
}
