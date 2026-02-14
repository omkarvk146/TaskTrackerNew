using TaskTracker.API.Enums;
using TaskTracker.API.Entities;
namespace TaskTracker.API.Entities;

public class Ticket
{
    public int TicketId { get; set; }

    public string Title { get; set; } = "";

    public string? Description { get; set; }

    public Priority Priority { get; set; }

    public TicketStatus Status { get; set; }

    public DateTime? DueDate { get; set; }

    public int ProjectId { get; set; }

    public int? AssignedToUserId { get; set; }

    public Project? Project { get; set; }
    public User? AssignedToUser { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
