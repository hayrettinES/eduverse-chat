using System.ComponentModel.DataAnnotations;

namespace EduVerseChat.Models;

public class Card
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
    public int HeadingId { get; set; }
    public int Position { get; set; }
    public int? AssignedToUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Heading Heading { get; set; } = null!;
    public User? AssignedTo { get; set; }
}
