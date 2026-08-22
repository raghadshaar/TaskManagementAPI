using TaskManagementSystem.Application.DTOs.Comment;

namespace TaskManagementSystem.Application.Interfaces.Services;

public interface ICommentService
{
    Task<IEnumerable<CommentDto>> GetCommentsByTaskIdAsync(int taskId, int userId);
    Task<CommentDto?> GetCommentByIdAsync(int id, int userId);
    Task<CommentDto> CreateCommentAsync(CreateCommentDto commentDto, int userId);
    Task<bool> DeleteCommentAsync(int id, int userId);
}