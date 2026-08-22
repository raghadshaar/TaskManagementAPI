using TaskEntity = TaskManagementSystem.Domain.Entities.Task;
using TaskManagementSystem.Application.Models;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Interfaces.Repositories;

public interface ITaskRepository : IRepository<TaskEntity>
{
    Task<IEnumerable<TaskEntity>> GetFilteredAsync(TaskQueryParameters parameters, int userId);
    Task<IEnumerable<Label>> GetLabelsByTaskIdAsync(int taskId);
    Task<bool> AddLabelAsync(int taskId, int labelId);
    Task<bool> RemoveLabelAsync(int taskId, int labelId);
}