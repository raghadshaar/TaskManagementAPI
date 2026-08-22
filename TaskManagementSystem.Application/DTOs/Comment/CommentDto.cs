namespace TaskManagementSystem.Application.DTOs.Comment;

public class CommentDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public int TaskId { get; set; }
    public int UserId { get; set; }
}