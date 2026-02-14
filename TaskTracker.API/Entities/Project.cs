using System.ComponentModel.DataAnnotations;

namespace TaskTracker.API.Entities;

public class Project
{
    public int ProjectId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsArchived { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // optional navigation (safe)
    public ICollection<Ticket>? Tickets { get; set; }
}
