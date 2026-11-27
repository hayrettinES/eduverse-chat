using System.ComponentModel.DataAnnotations;

namespace EduVerseChat.Models;

public class Message
{
    public int Id { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    public int WorkspaceId { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Workspace Workspace { get; set; } = null!;
    public User User { get; set; } = null!;
}
