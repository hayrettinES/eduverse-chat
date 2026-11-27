using System.ComponentModel.DataAnnotations;

namespace EduVerseChat.Models;

public class Heading
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    public int WorkspaceId { get; set; }
    public int Position { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Workspace Workspace { get; set; } = null!;
    public List<Card> Cards { get; set; } = new();
}
