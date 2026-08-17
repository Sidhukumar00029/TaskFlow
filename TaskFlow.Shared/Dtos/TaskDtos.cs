namespace TaskFlow.Shared.Dtos;

public enum TaskStatusDto
{
    ToDo = 0,
    InProgress = 1,
    Done = 2
}

public enum TaskPriorityDto
{
    Low = 0,
    Medium = 1,
    High = 2
}

public class TaskItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatusDto Status { get; set; }
    public TaskPriorityDto Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string? AssigneeName { get; set; }
}

public class TaskCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriorityDto Priority { get; set; } = TaskPriorityDto.Medium;
    public DateTime? DueDate { get; set; }
    public int ProjectId { get; set; }
}

public class TaskUpdateDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatusDto Status { get; set; }
    public TaskPriorityDto Priority { get; set; }
    public DateTime? DueDate { get; set; }
}

public class TaskStatusUpdateDto
{
    public TaskStatusDto Status { get; set; }
}

public class DashboardStatsDto
{
    public int TotalProjects { get; set; }
    public int TotalTasks { get; set; }
    public int ToDoCount { get; set; }
    public int InProgressCount { get; set; }
    public int DoneCount { get; set; }
    public int OverdueCount { get; set; }
}
