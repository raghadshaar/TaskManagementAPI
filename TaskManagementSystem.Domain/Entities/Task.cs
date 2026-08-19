using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TaskManagementSystem.Domain.Enums;
using TaskStatus = TaskManagementSystem.Domain.Enums.TaskStatus;
namespace TaskManagementSystem.Domain.Entities;
public class Task
{
    public int Id { get; set; }
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(2000)]
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.Pending;
    public TimeSpan? EstimatedTime { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime LastUpdatedDate { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;
    public int? AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<TaskLabel> TaskLabels { get; set; } = new List<TaskLabel>();
    [NotMapped]
    public bool IsOverdue => DueDate < DateTime.UtcNow && Status != TaskStatus.Completed;
}