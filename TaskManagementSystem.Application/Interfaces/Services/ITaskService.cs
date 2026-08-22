using TaskManagementSystem.Application.DTOs.Labels;
using TaskManagementSystem.Application.DTOs.Tasks;
using TaskManagementSystem.Application.Models;
using TaskStatus = TaskManagementSystem.Domain.Enums.TaskStatus;

namespace TaskManagementSystem.Application.Interfaces.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskDto>> GetTasksAsync(TaskQueryParameters parameters, int userId);
    Task<TaskDto?> GetTaskByIdAsync(int id, int userId);
    Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, int createdByUserId);
    Task<bool> DeleteTaskAsync(int id, int userId);
    Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskDto dto, int userId);
    Task<TaskDto?> UpdateStatusAsync(int id, TaskStatus newStatus, int userId);
    Task<IEnumerable<LabelDto>> GetTaskLabelsAsync(int taskId, int userId);
    Task<bool> AddLabelToTaskAsync(int taskId, int labelId, int userId);
    Task<bool> RemoveLabelFromTaskAsync(int taskId, int labelId, int userId);
}