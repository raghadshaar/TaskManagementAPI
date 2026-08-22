using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Application.DTOs.Comments;

public class CreateCommentDto
{
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;

    [Required]
    public int TaskId { get; set; }
}