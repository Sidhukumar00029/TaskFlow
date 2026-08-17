using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Domain.Entities;
using TaskFlow.Shared.Dtos;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TasksController(ApplicationDbContext db)
    {
        _db = db;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    private static TaskItemDto ToDto(TaskItem t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        Status = (TaskStatusDto)t.Status,
        Priority = (TaskPriorityDto)t.Priority,
        DueDate = t.DueDate,
        ProjectId = t.ProjectId,
        ProjectName = t.Project?.Name ?? string.Empty,
        AssigneeName = t.Assignee?.DisplayName
    };

    [HttpGet]
    public async Task<ActionResult<List<TaskItemDto>>> GetAll([FromQuery] int? projectId)
    {
        var query = _db.Tasks
            .Include(t => t.Project)
            .Include(t => t.Assignee)
            .Where(t => t.Project!.OwnerId == UserId);

        if (projectId.HasValue)
        {
            query = query.Where(t => t.ProjectId == projectId.Value);
        }

        var tasks = await query.OrderBy(t => t.Status).ThenByDescending(t => t.Priority).ToListAsync();
        return Ok(tasks.Select(ToDto).ToList());
    }

    [HttpPost]
    public async Task<ActionResult<TaskItemDto>> Create(TaskCreateDto dto)
    {
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == dto.ProjectId && p.OwnerId == UserId);
        if (project is null) return BadRequest("Project not found.");

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = (TaskPriority)dto.Priority,
            DueDate = dto.DueDate,
            ProjectId = dto.ProjectId,
            AssigneeId = UserId,
            Status = TaskFlow.Domain.Entities.TaskStatus.ToDo
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        task.Project = project;
        return CreatedAtAction(nameof(GetAll), ToDto(task));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TaskUpdateDto dto)
    {
        var task = await _db.Tasks.Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id && t.Project!.OwnerId == UserId);
        if (task is null) return NotFound();

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.Status = (TaskFlow.Domain.Entities.TaskStatus)dto.Status;
        task.Priority = (TaskPriority)dto.Priority;
        task.DueDate = dto.DueDate;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, TaskStatusUpdateDto dto)
    {
        var task = await _db.Tasks.Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id && t.Project!.OwnerId == UserId);
        if (task is null) return NotFound();

        task.Status = (TaskFlow.Domain.Entities.TaskStatus)dto.Status;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Tasks.Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id && t.Project!.OwnerId == UserId);
        if (task is null) return NotFound();

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
