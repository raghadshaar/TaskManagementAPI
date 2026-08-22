using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Application.DTOs.Comment;

public class CreateCommentDto
{
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;

    [Required]
    public int TaskId { get; set; }
}