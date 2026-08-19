using System.ComponentModel.DataAnnotations;
namespace TaskManagementSystem.Domain.Entities;
public class Project
{
    public int Id { get; set; }
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(2000)]
    public string? Description { get; set; }
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
    public ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
}