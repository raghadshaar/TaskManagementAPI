using TaskEntity = TaskManagementSystem.Domain.Entities.Task;

namespace TaskManagementSystem.Application.Interfaces.Repositories;

public interface ITaskRepository : IRepository<TaskEntity>
{
    Task<IEnumerable<TaskEntity>> GetFilteredAsync(
        string? search,
        int? status,
        int? priority,
        DateTime? dueDateFrom,
        DateTime? dueDateTo,
        string? sortBy,
        bool descending = false);

    Task<IEnumerable<TaskEntity>> GetPagedAsync(
        int pageNumber,
        int pageSize);
}