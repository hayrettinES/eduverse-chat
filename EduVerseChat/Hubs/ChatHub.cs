using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using EduVerseChat.Data;
using EduVerseChat.Models;
using Microsoft.EntityFrameworkCore;

namespace EduVerseChat.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly AppDbContext _context;

    public ChatHub(AppDbContext context)
    {
        _context = context;
    }

    private int GetUserId() => int.Parse(Context.User!.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
    private string GetUsername() => Context.User!.FindFirst(System.Security.Claims.ClaimTypes.Name)!.Value;

    public async Task JoinWorkspace(int workspaceId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"workspace-{workspaceId}");
    }

    public async Task LeaveWorkspace(int workspaceId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"workspace-{workspaceId}");
    }

    public async Task SendMessage(int workspaceId, string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return;

        var userId = GetUserId();
        var username = GetUsername();

        var isMember = await _context.WorkspaceMembers.AnyAsync(wm => wm.WorkspaceId == workspaceId && wm.UserId == userId);
        if (!isMember) return;

        var message = new Message
        {
            Content = content.Trim(),
            WorkspaceId = workspaceId,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        await Clients.Group($"workspace-{workspaceId}").SendAsync("ReceiveMessage", new
        {
            Id = message.Id,
            Content = message.Content,
            Username = username,
            UserId = userId,
            CreatedAt = message.CreatedAt.ToString("HH:mm")
        });
    }

    public async Task SendTyping(int workspaceId)
    {
        var username = GetUsername();
        await Clients.Group($"workspace-{workspaceId}").SendAsync("UserTyping", username, Context.ConnectionId);
    }
}
