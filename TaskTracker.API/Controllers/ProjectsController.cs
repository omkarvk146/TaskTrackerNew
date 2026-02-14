using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Data;
using TaskTracker.API.Entities;
using Microsoft.AspNetCore.Authorization;
using TaskTracker.API.Controllers;
namespace TaskTracker.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProjectsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/projects
    [HttpGet]
    public async Task<IActionResult> GetProjects()
    {
        var projects = await _context.Projects
            .Where(p => !p.IsArchived)
            .ToListAsync();

        return Ok(projects);
    }

    // GET: api/projects/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProject(int id)
    {
        var project = await _context.Projects.FindAsync(id);

        if (project == null)
            return NotFound();

        return Ok(project);
    }

    // POST: api/projects
    [HttpPost]
    public async Task<IActionResult> CreateProject(Project project)
    {
        //[ Project project ] => Converts Json Object to Project Entity
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProject),
            new { id = project.ProjectId },
            project);
    }

    // PUT: api/projects/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(int id, Project updated)
    {
        var project = await _context.Projects.FindAsync(id);

        if (project == null)
            return NotFound();

        project.Name = updated.Name;
        project.Description = updated.Description;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/projects/5 (Soft Delete)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var project = await _context.Projects.FindAsync(id);

        if (project == null)
            return NotFound();

        project.IsArchived = true;

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
