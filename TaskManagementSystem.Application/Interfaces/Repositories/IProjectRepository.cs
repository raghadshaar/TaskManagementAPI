using TaskManagementSystem.Domain.Entities;
using Task = TaskManagementSystem.Domain.Entities.Task;

namespace TaskManagementSystem.Application.Interfaces.Repositories;

public interface IProjectRepository : IRepository<Project>
{
    Task<IEnumerable<Task>> GetTasksByProjectIdAsync(int projectId);
    Task<bool> IsUserMemberAsync(int projectId, int userId);
    Task<IEnumerable<Project>> GetProjectsByUserIdAsync(int userId);
    Task<IEnumerable<ProjectMember>> GetMembersAsync(int projectId);
    Task<bool> AddMemberAsync(int projectId, int userId);
    Task<bool> RemoveMemberAsync(int projectId, int userId);
}