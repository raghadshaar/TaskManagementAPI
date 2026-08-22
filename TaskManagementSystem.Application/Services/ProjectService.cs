using AutoMapper;
using TaskManagementSystem.Application.DTOs.Projects;
using TaskManagementSystem.Application.DTOs.Tasks;
using TaskManagementSystem.Application.Interfaces.Repositories;
using TaskManagementSystem.Application.Interfaces.Services;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IRepository<Project> _projectRepository;
    private readonly IProjectRepository _projectSpecificRepository;
    private readonly IMapper _mapper;

    public ProjectService(
        IRepository<Project> projectRepository,
        IProjectRepository projectSpecificRepository,
        IMapper mapper)
    {
        _projectRepository = projectRepository;
        _projectSpecificRepository = projectSpecificRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProjectDto>> GetProjectsAsync()
    {
        var projects = await _projectRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<ProjectDto>>(projects);
    }

    public async Task<ProjectDto?> GetProjectByIdAsync(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);

        return project == null ? null: _mapper.Map<ProjectDto>(project);
    }

    public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto projectDto)
    {
        var project = _mapper.Map<Project>(projectDto);

        await _projectRepository.AddAsync(project);
        await _projectRepository.SaveAsync();

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<ProjectDto?> UpdateProjectAsync(int id, CreateProjectDto projectDto)
    {
        var project = await _projectRepository.GetByIdAsync(id);

        if (project == null)
        {
            return null;
        }

        _mapper.Map(projectDto, project);

        _projectRepository.Update(project);
        await _projectRepository.SaveAsync();

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<bool> DeleteProjectAsync(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);

        if (project == null)
        {
            return false;
        }

        _projectRepository.Delete(project);
        await _projectRepository.SaveAsync();

        return true;
    }

    public async Task<IEnumerable<TaskDto>> GetProjectTasksAsync(int projectId)
    {
        var project = await _projectRepository.GetByIdAsync(projectId);

        if (project == null)
        {
            return Enumerable.Empty<TaskDto>();
        }

        var tasks = await _projectSpecificRepository
            .GetTasksByProjectIdAsync(projectId);

        return _mapper.Map<IEnumerable<TaskDto>>(tasks);
    }
}