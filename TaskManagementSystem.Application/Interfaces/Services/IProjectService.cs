using TaskManagementSystem.Application.DTOs.Projects;

namespace TaskManagementSystem.Application.Interfaces.Services;

public interface IProjectService
{
    Task<IEnumerable<ProjectDto>> GetProjectsAsync();

    Task<ProjectDto?> GetProjectByIdAsync(int id);

    Task<ProjectDto> CreateProjectAsync(CreateProjectDto projectDto);

    Task<ProjectDto?> UpdateProjectAsync(int id, CreateProjectDto projectDto);

    Task<bool> DeleteProjectAsync(int id);
}