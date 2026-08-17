using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Shared.Dtos;
using DomainTaskStatus = TaskFlow.Domain.Entities.TaskStatus;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public DashboardController(ApplicationDbContext db)
    {
        _db = db;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStatsDto>> GetStats()
    {
        var tasks = await _db.Tasks
            .Include(t => t.Project)
            .Where(t => t.Project!.OwnerId == UserId)
            .ToListAsync();

        var stats = new DashboardStatsDto
        {
            TotalProjects = await _db.Projects.CountAsync(p => p.OwnerId == UserId),
            TotalTasks = tasks.Count,
            ToDoCount = tasks.Count(t => t.Status == DomainTaskStatus.ToDo),
            InProgressCount = tasks.Count(t => t.Status == DomainTaskStatus.InProgress),
            DoneCount = tasks.Count(t => t.Status == DomainTaskStatus.Done),
            OverdueCount = tasks.Count(t => t.DueDate.HasValue && t.DueDate.Value.Date < DateTime.UtcNow.Date && t.Status != DomainTaskStatus.Done)
        };

        return Ok(stats);
    }
}
