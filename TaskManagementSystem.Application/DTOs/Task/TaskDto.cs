using TaskManagementSystem.Domain.Enums;
namespace TaskManagementSystem.Application.DTOs.Tasks;
public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; }
    public Domain.Enums.TaskStatus Status { get; set; }
    public TimeSpan? EstimatedTime { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime LastUpdatedDate { get; set; }
    public bool IsOverdue { get; set; }
    public int ProjectId { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssignedToUserId { get; set; }
}