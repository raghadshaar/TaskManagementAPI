using TaskManagementSystem.Application.DTOs.Comment;

namespace TaskManagementSystem.Application.Interfaces.Services;

public interface ICommentService
{
    Task<IEnumerable<CommentDto>> GetCommentsByTaskIdAsync(int taskId);

    Task<CommentDto?> GetCommentByIdAsync(int id);

    Task<CommentDto> CreateCommentAsync(
        CreateCommentDto commentDto,
        int userId);

    Task<bool> DeleteCommentAsync(int id);
}