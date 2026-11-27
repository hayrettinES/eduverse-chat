using System.ComponentModel.DataAnnotations;

namespace EduVerseChat.Models;

public class Workspace
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public int OwnerId { get; set; }
    public string InviteCode { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User Owner { get; set; } = null!;
    public List<WorkspaceMember> Members { get; set; } = new();
    public List<Heading> Headings { get; set; } = new();
    public List<Message> Messages { get; set; } = new();
}

public class WorkspaceMember
{
    public int Id { get; set; }
    public int WorkspaceId { get; set; }
    public int UserId { get; set; }
    public string Role { get; set; } = "member";
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Workspace Workspace { get; set; } = null!;
    public User User { get; set; } = null!;
}
