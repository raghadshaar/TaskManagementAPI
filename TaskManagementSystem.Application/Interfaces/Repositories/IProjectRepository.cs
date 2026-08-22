using TaskManagementSystem.Domain.Entities;
using Task = TaskManagementSystem.Domain.Entities.Task;

namespace TaskManagementSystem.Application.Interfaces.Repositories;

public interface IProjectRepository : IRepository<Project>
{
    Task<IEnumerable<Task>> GetTasksByProjectIdAsync(int projectId);
}س