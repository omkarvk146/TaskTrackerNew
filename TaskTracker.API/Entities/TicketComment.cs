using System.ComponentModel.DataAnnotations;

namespace TaskTracker.API.Entities;

public class TicketComment
{
    [Key] // ⭐ IMPORTANT
    public int CommentId { get; set; }

    public int TicketId { get; set; }
    public int UserId { get; set; }

    [Required]
    [MaxLength(500)]
    public string Comment { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Ticket? Ticket { get; set; }
    public User? User { get; set; }
}
