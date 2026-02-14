using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Data;
using TaskTracker.API.Entities;
using TaskTracker.API.Enums;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]   // ✅ REQUIRED
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TicketsController(AppDbContext context)
    {
        _context = context;
    }

    // =========================================================
    // GET: api/tickets  (filters + pagination)
    // =========================================================
    [HttpGet]
    public async Task<IActionResult> GetTickets(
        string? search,
        string? status,
        string? priority,
        int? projectId,
        bool? overdue,
        int page = 1,
        int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Tickets.AsQueryable();

        // search
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(t =>
                t.Title.Contains(search) ||
                (t.Description != null && t.Description.Contains(search)));
        }

        //  status filter
        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<TicketStatus>(status, true, out var statusEnum))
        {
            query = query.Where(t => t.Status == statusEnum);
        }

        //  priority filter
        if (!string.IsNullOrWhiteSpace(priority) &&
            Enum.TryParse<Priority>(priority, true, out var priorityEnum))
        {
            query = query.Where(t => t.Priority == priorityEnum);
        }

        //  project filter
        if (projectId.HasValue)
        {
            query = query.Where(t => t.ProjectId == projectId.Value);
        }

        //  overdue filter
        if (overdue == true)
        {
            query = query.Where(t =>
                t.DueDate.HasValue &&
                t.DueDate.Value < DateTime.UtcNow &&
                t.Status != TicketStatus.Closed);
        }

        var totalCount = await query.CountAsync();

        var tickets = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            totalCount,
            page,
            pageSize,
            data = tickets
        });
    }

    // GET: api/tickets/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTicket(int id)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.TicketId == id);

        if (ticket == null)
            return NotFound();

        return Ok(ticket);
    }

    // POST: api/tickets
    [HttpPost]
    public async Task<IActionResult> CreateTicket(CreateTicketRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest("Title is required.");

        if (!Enum.TryParse<Priority>(request.Priority, true, out var priorityEnum))
            return BadRequest("Invalid priority.");

        if (!Enum.TryParse<TicketStatus>(request.Status, true, out var statusEnum))
            return BadRequest("Invalid status.");

        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            Priority = priorityEnum,
            Status = statusEnum,
            ProjectId = request.ProjectId,
            AssignedToUserId = request.AssignedToUserId,
            DueDate = request.DueDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTicket),
            new { id = ticket.TicketId },
            ticket);
    }

    // PATCH: api/tickets/{id}/status
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();

        if (!Enum.TryParse<TicketStatus>(status, true, out var statusEnum))
            return BadRequest("Invalid status.");

        ticket.Status = statusEnum;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // 
    // PATCH: api/tickets/{id}/assign/{userId}
    [HttpPatch("{id}/assign/{userId}")]
    public async Task<IActionResult> AssignUser(int id, int userId)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();

        ticket.AssignedToUserId = userId;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // GET: api/tickets/{id}/comments
    [HttpGet("{id}/comments")]
    public async Task<IActionResult> GetComments(int id)
    {
        var comments = await _context.TicketComments
            .Where(c => c.TicketId == id)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(comments);
    }

    // POST: api/tickets/{id}/comments
    [HttpPost("{id}/comments")]
    public async Task<IActionResult> AddComment(int id, AddCommentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Comment))
            return BadRequest("Comment is required.");

        var comment = new TicketComment
        {
            TicketId = id,
            UserId = request.UserId,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.TicketComments.Add(comment);
        await _context.SaveChangesAsync();

        return Ok(comment);
    }

    // DASHBOARD
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var now = DateTime.UtcNow;

        var totalOpen = await _context.Tickets.CountAsync(t => t.Status == TicketStatus.Open);
        var totalInProgress = await _context.Tickets.CountAsync(t => t.Status == TicketStatus.InProgress);
        var totalResolved = await _context.Tickets.CountAsync(t => t.Status == TicketStatus.Resolved);
        var totalClosed = await _context.Tickets.CountAsync(t => t.Status == TicketStatus.Closed);

        var overdueTickets = await _context.Tickets
            .Where(t => t.DueDate.HasValue &&
                        t.DueDate < now &&
                        t.Status != TicketStatus.Closed)
            .OrderBy(t => t.DueDate)
            .Take(5)
            .Select(t => new
            {
                t.TicketId,
                t.Title,
                t.DueDate
            })
            .ToListAsync();

        var recentTickets = await _context.Tickets
            .OrderByDescending(t => t.UpdatedAt)
            .Take(5)
            .Select(t => new
            {
                t.TicketId,
                t.Title,
                Status = t.Status.ToString(),
                t.UpdatedAt
            })
            .ToListAsync();

        return Ok(new
        {
            totalOpen,
            totalInProgress,
            totalResolved,
            totalClosed,
            overdueTickets,
            recentTickets
        });
    }
}

// ================= DTOs =================

public class CreateTicketRequest
{
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string Priority { get; set; } = "";
    public string Status { get; set; } = "";
    public int ProjectId { get; set; }
    public int? AssignedToUserId { get; set; }
    public DateTime? DueDate { get; set; }
}

public class AddCommentRequest
{
    public int UserId { get; set; }
    public string Comment { get; set; } = "";
}
