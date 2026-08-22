using AutoMapper;
using TaskManagementSystem.Application.DTOs.Comment;
using TaskManagementSystem.Application.Interfaces.Repositories;
using TaskManagementSystem.Application.Interfaces.Services;
using TaskManagementSystem.Domain.Entities;
using TaskEntity = TaskManagementSystem.Domain.Entities.Task;

namespace TaskManagementSystem.Application.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IRepository<TaskEntity> _taskRepository;
    private readonly IMapper _mapper;

    public CommentService(ICommentRepository commentRepository, IRepository<TaskEntity> taskRepository, IMapper mapper)
    {
        _commentRepository = commentRepository;
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CommentDto>> GetCommentsByTaskIdAsync(int taskId, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);

        if (task == null)
        {
            return Enumerable.Empty<CommentDto>();
        }

        EnsureUserCanAccessTask(task, userId);

        var comments = await _commentRepository.GetByTaskIdAsync(taskId);

        return _mapper.Map<IEnumerable<CommentDto>>(comments);
    }

    public async Task<CommentDto?> GetCommentByIdAsync(int id, int userId)
    {
        var comment = await _commentRepository.GetByIdAsync(id);

        if (comment == null)
        {
            return null;
        }

        var task = await _taskRepository.GetByIdAsync(comment.TaskId);

        if (task == null)
        {
            return null;
        }

        EnsureUserCanAccessTask(task, userId);

        return _mapper.Map<CommentDto>(comment);
    }

    public async Task<CommentDto> CreateCommentAsync(CreateCommentDto commentDto, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(commentDto.TaskId);

        if (task == null)
        {
            throw new KeyNotFoundException("Task not found.");
        }

        EnsureUserCanAccessTask(task, userId);

        var comment = new Comment
        {
            Content = commentDto.Content,
            TaskId = commentDto.TaskId,
            UserId = userId,
            CreatedDate = DateTime.UtcNow
        };

        await _commentRepository.AddAsync(comment);
        await _commentRepository.SaveAsync();

        return _mapper.Map<CommentDto>(comment);
    }

    public async Task<bool> DeleteCommentAsync(int id, int userId)
    {
        var comment = await _commentRepository.GetByIdAsync(id);

        if (comment == null)
        {
            return false;
        }

        if (comment.UserId != userId)
        {
            throw new UnauthorizedAccessException(
                "You are not allowed to delete this comment.");
        }

        _commentRepository.Delete(comment);
        await _commentRepository.SaveAsync();

        return true;
    }

    private static void EnsureUserCanAccessTask(TaskEntity task, int userId)
    {
        if (task.CreatedByUserId != userId &&
            task.AssignedToUserId != userId)
        {
            throw new UnauthorizedAccessException(
                "You are not allowed to access this task.");
        }
    }
}