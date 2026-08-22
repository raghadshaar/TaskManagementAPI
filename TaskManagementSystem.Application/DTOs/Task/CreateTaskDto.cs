using System.ComponentModel.DataAnnotations;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.DTOs.Tasks;

public class CreateTaskDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(2000)]
    public string? Description { get; set; }
    [Required]
    public TaskPriority Priority { get; set; }
    public TimeSpan? EstimatedTime { get; set; }
    [Required]
    public DateTime DueDate { get; set; }
    [Required]
    public int ProjectId { get; set; }
    public int? AssignedToUserId { get; set; }
}