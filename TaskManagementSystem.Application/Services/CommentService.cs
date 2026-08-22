using AutoMapper;
using TaskManagementSystem.Application.DTOs.Comments;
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

    public CommentService(
        ICommentRepository commentRepository,
        IRepository<TaskEntity> taskRepository,
        IMapper mapper)
    {
        _commentRepository = commentRepository;
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CommentDto>> GetCommentsByTaskIdAsync(int taskId)
    {
        var comments = await _commentRepository.GetByTaskIdAsync(taskId);

        return _mapper.Map<IEnumerable<CommentDto>>(comments);
    }

    public async Task<CommentDto?> GetCommentByIdAsync(int id)
    {
        var comment = await _commentRepository.GetByIdAsync(id);

        return comment == null
            ? null
            : _mapper.Map<CommentDto>(comment);
    }

    public async Task<CommentDto> CreateCommentAsync(CreateCommentDto commentDto,int userId)
    {
        var task = await _taskRepository.GetByIdAsync(commentDto.TaskId);

        if (task == null)
        {
            throw new KeyNotFoundException("Task not found.");
        }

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

    public async Task<bool> DeleteCommentAsync(int id)
    {
        var comment = await _commentRepository.GetByIdAsync(id);

        if (comment == null)
        {
            return false;
        }

        _commentRepository.Delete(comment);
        await _commentRepository.SaveAsync();

        return true;
    } 
}