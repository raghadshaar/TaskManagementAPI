using AutoMapper;
using TaskManagementSystem.Application.DTOs.Tasks;
using TaskManagementSystem.Application.Interfaces.Repositories;
using TaskManagementSystem.Application.Interfaces.Services;
using TaskManagementSystem.Application.Models;
using TaskEntity = TaskManagementSystem.Domain.Entities.Task;
using TaskManagementSystem.Domain.Enums;
using TaskStatus = TaskManagementSystem.Domain.Enums.TaskStatus;
using TaskManagementSystem.Application.DTOs.Labels;

namespace TaskManagementSystem.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;
    private readonly ILabelRepository _labelRepository;

    public TaskService(ITaskRepository taskRepository, IMapper mapper, ILabelRepository labelRepository)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
        _labelRepository = labelRepository;
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, int createdByUserId)
    {
        var task = _mapper.Map<TaskEntity>(dto);

        task.Status =  TaskStatus.Pending;
        task.CreatedDate = DateTime.UtcNow;
        task.LastUpdatedDate = DateTime.UtcNow;
        task.CreatedByUserId = createdByUserId;

        await _taskRepository.AddAsync(task);
        await _taskRepository.SaveAsync();

        return _mapper.Map<TaskDto>(task);
    }
    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task == null)
            return false;

        _taskRepository.Delete(task);
        await _taskRepository.SaveAsync();

        return true;
    }

    public async Task<TaskDto?> GetTaskByIdAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task == null)
            return null;

        return _mapper.Map<TaskDto>(task);
    }

    public async Task<IEnumerable<TaskDto>> GetTasksAsync(TaskQueryParameters parameters)
    {
        var tasks = await _taskRepository.GetFilteredAsync(parameters);

        return _mapper.Map<IEnumerable<TaskDto>>(tasks);
    }

    public async Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskDto dto)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task == null)
            return null;

        _mapper.Map(dto, task);

        task.LastUpdatedDate = DateTime.UtcNow;

        _taskRepository.Update(task);
        await _taskRepository.SaveAsync();

        return _mapper.Map<TaskDto>(task);
    }
    public async Task<TaskDto?> UpdateStatusAsync(int id, TaskStatus newStatus)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task == null)
            return null;

        if (!IsValidStatusTransition(task.Status, newStatus))
            throw new InvalidOperationException(
                $"Cannot change task status from {task.Status} to {newStatus}.");

        task.Status = newStatus;
        task.LastUpdatedDate = DateTime.UtcNow;

        _taskRepository.Update(task);
        await _taskRepository.SaveAsync();

        return _mapper.Map<TaskDto>(task);
    }
    private static bool IsValidStatusTransition(TaskStatus currentStatus, TaskStatus newStatus)
    {
        if (newStatus == TaskStatus.Cancelled)
            return currentStatus != TaskStatus.Cancelled;

        return currentStatus switch
        {
            TaskStatus.Pending =>
                newStatus == TaskStatus.InProgress,

            TaskStatus.InProgress =>
                newStatus == TaskStatus.Completed,

            _ => false
        };
    }
    public async Task<IEnumerable<LabelDto>> GetTaskLabelsAsync(int taskId)
    {
        var labels = await _taskRepository.GetLabelsByTaskIdAsync(taskId);

        return _mapper.Map<IEnumerable<LabelDto>>(labels);
    }

    public async Task<bool> AddLabelToTaskAsync(int taskId, int labelId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);

        if (task == null)
        {
            return false;
        }

        var label = await _labelRepository.GetByIdAsync(labelId);

        if (label == null)
        {
            return false;
        }

        return await _taskRepository.AddLabelAsync(taskId, labelId);
    }

    public async Task<bool> RemoveLabelFromTaskAsync(int taskId, int labelId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);

        if (task == null)
        {
            return false;
        }

        return await _taskRepository.RemoveLabelAsync(taskId, labelId);
    }

}