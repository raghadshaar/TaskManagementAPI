using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Domain.Entities;

public class Label
{
    public int Id { get; set; }
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public ICollection<TaskLabel> TaskLabels { get; set; } = new List<TaskLabel>();
}