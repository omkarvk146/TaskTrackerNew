using System.ComponentModel.DataAnnotations;
using TaskTracker.API.Enums;

namespace TaskTracker.API.Entities;

public class Ticket
{
    public int TicketId { get; set; }

    [Required]
    [MaxLength(120)]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public Priority Priority { get; set; } = Priority.Medium;

    public TicketStatus Status { get; set; } = TicketStatus.Open;

    public DateTime? DueDate { get; set; }

    // Foreign Key
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
