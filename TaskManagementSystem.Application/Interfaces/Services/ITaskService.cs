using TaskManagementSystem.Application.DTOs.Tasks;
using TaskManagementSystem.Application.Models;
using TaskStatus = TaskManagementSystem.Domain.Enums.TaskStatus;

namespace TaskManagementSystem.Application.Interfaces.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskDto>> GetTasksAsync(TaskQueryParameters parameters);
    Task<TaskDto?> GetTaskByIdAsync(int id);
    Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, int createdByUserId);
    Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskDto dto);
    Task<bool> DeleteTaskAsync(int id);
    Task<TaskDto?> UpdateStatusAsync(int id, TaskStatus newStatus);
}