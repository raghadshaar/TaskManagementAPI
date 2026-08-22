using AutoMapper;
using TaskManagementSystem.Application.DTOs.Labels;
using TaskManagementSystem.Application.DTOs.Tasks;
using TaskManagementSystem.Application.Interfaces.Repositories;
using TaskManagementSystem.Application.Interfaces.Services;
using TaskManagementSystem.Application.Models;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Enums;
using TaskEntity = TaskManagementSystem.Domain.Entities.Task;
using TaskStatus = TaskManagementSystem.Domain.Enums.TaskStatus;

namespace TaskManagementSystem.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IRepository<Project> _projectRepository;
    private readonly IRepository<User> _userRepository;
    private readonly IMapper _mapper;
    private readonly ILabelRepository _labelRepository;

    public TaskService(ITaskRepository taskRepository, IRepository<Project> projectRepository, IRepository<User> userRepository, IMapper mapper, ILabelRepository labelRepository)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _mapper = mapper;
        _labelRepository = labelRepository;
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, int createdByUserId)
    {
        if (!Enum.IsDefined(typeof(TaskPriority), dto.Priority))
        {
            throw new ArgumentException("Invalid task priority.");
        }

        var project = await _projectRepository.GetByIdAsync(dto.ProjectId);

        if (project == null)
        {
            throw new KeyNotFoundException("Project not found.");
        }

        if (dto.AssignedToUserId.HasValue)
        {
            var assignedUser = await _userRepository.GetByIdAsync(dto.AssignedToUserId.Value);

            if (assignedUser == null)
            {
                throw new KeyNotFoundException("Assigned user not found.");
            }
        }

        var task = _mapper.Map<TaskEntity>(dto);

        task.Status = TaskStatus.Pending;
        task.CreatedDate = DateTime.UtcNow;
        task.LastUpdatedDate = DateTime.UtcNow;
        task.CreatedByUserId = createdByUserId;

        await _taskRepository.AddAsync(task);
        await _taskRepository.SaveAsync();

        return _mapper.Map<TaskDto>(task);
    }

    public async Task<IEnumerable<TaskDto>> GetTasksAsync(TaskQueryParameters parameters, int userId)
    {
        var tasks = await _taskRepository.GetFilteredAsync(parameters, userId);

        return _mapper.Map<IEnumerable<TaskDto>>(tasks);
    }

    public async Task<TaskDto?> GetTaskByIdAsync(int id, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task == null)
        {
            return null;
        }

        EnsureUserCanAccessTask(task, userId);

        return _mapper.Map<TaskDto>(task);
    }

    public async Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskDto dto, int userId)
    {
        if (!Enum.IsDefined(typeof(TaskPriority), dto.Priority))
        {
            throw new ArgumentException("Invalid task priority.");
        }

        var task = await _taskRepository.GetByIdAsync(id);

        if (task == null)
        {
            return null;
        }

        if (task.CreatedByUserId != userId)
        {
            throw new UnauthorizedAccessException(
                "You are not allowed to update this task.");
        }

        if (dto.AssignedToUserId.HasValue)
        {
            var assignedUser = await _userRepository.GetByIdAsync(dto.AssignedToUserId.Value);

            if (assignedUser == null)
            {
                throw new KeyNotFoundException("Assigned user not found.");
            }
        }

        _mapper.Map(dto, task);

        task.LastUpdatedDate = DateTime.UtcNow;

        _taskRepository.Update(task);
        await _taskRepository.SaveAsync();

        return _mapper.Map<TaskDto>(task);
    }

    public async Task<bool> DeleteTaskAsync(int id, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task == null)
        {
            return false;
        }

        if (task.CreatedByUserId != userId)
        {
            throw new UnauthorizedAccessException(
                "You are not allowed to delete this task.");
        }

        _taskRepository.Delete(task);
        await _taskRepository.SaveAsync();

        return true;
    }

    public async Task<TaskDto?> UpdateStatusAsync(int id, TaskStatus newStatus, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task == null)
        {
            return null;
        }

        EnsureUserCanAccessTask(task, userId);

        if (!IsValidStatusTransition(task.Status, newStatus))
        {
            throw new InvalidOperationException(
                $"Cannot change task status from {task.Status} to {newStatus}.");
        }

        task.Status = newStatus;
        task.LastUpdatedDate = DateTime.UtcNow;

        _taskRepository.Update(task);
        await _taskRepository.SaveAsync();

        return _mapper.Map<TaskDto>(task);
    }

    public async Task<IEnumerable<LabelDto>> GetTaskLabelsAsync(int taskId, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);

        if (task == null)
        {
            return Enumerable.Empty<LabelDto>();
        }

        EnsureUserCanAccessTask(task, userId);

        var labels = await _taskRepository.GetLabelsByTaskIdAsync(taskId);

        return _mapper.Map<IEnumerable<LabelDto>>(labels);
    }

    public async Task<bool> AddLabelToTaskAsync(int taskId, int labelId, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);

        if (task == null)
        {
            return false;
        }

        EnsureUserCanAccessTask(task, userId);

        var label = await _labelRepository.GetByIdAsync(labelId);

        if (label == null)
        {
            return false;
        }

        return await _taskRepository.AddLabelAsync(taskId, labelId);
    }

    public async Task<bool> RemoveLabelFromTaskAsync(int taskId, int labelId, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);

        if (task == null)
        {
            return false;
        }

        EnsureUserCanAccessTask(task, userId);

        return await _taskRepository.RemoveLabelAsync(taskId, labelId);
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

    private static bool IsValidStatusTransition(TaskStatus currentStatus, TaskStatus newStatus)
    {
        if (newStatus == TaskStatus.Cancelled)
        {
            return currentStatus != TaskStatus.Cancelled;
        }

        return currentStatus switch
        {
            TaskStatus.Pending => newStatus == TaskStatus.InProgress,
            TaskStatus.InProgress => newStatus == TaskStatus.Completed,
            _ => false
        };
    }
}