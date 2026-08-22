using TaskManagementSystem.Application.DTOs.Projects;
using TaskManagementSystem.Application.DTOs.Tasks;

namespace TaskManagementSystem.Application.Interfaces.Services;

public interface IProjectService
{
    Task<IEnumerable<ProjectDto>> GetProjectsAsync(int userId);
    Task<ProjectDto?> GetProjectByIdAsync(int id, int userId);
    Task<ProjectDto> CreateProjectAsync(CreateProjectDto projectDto, int userId);
    Task<ProjectDto?> UpdateProjectAsync(int id, CreateProjectDto projectDto, int userId);
    Task<bool> DeleteProjectAsync(int id, int userId);
    Task<IEnumerable<TaskDto>> GetProjectTasksAsync(int projectId, int userId);
}