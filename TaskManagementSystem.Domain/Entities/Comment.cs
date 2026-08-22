using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Domain.Entities;

public class Comment
{
    public int Id { get; set; }
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public int TaskId { get; set; }
    public Task Task { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}