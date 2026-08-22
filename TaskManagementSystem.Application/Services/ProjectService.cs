using AutoMapper;
using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Application.DTOs.Projects;
using TaskManagementSystem.Application.DTOs.Tasks;
using TaskManagementSystem.Application.Interfaces.Repositories;
using TaskManagementSystem.Application.Interfaces.Services;
using TaskManagementSystem.Domain.Entities;
using TaskEntity = TaskManagementSystem.Domain.Entities.Task;

namespace TaskManagementSystem.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IRepository<Project> _projectRepository;
    private readonly IProjectRepository _projectSpecificRepository;
    private readonly IRepository<ProjectMember> _projectMemberRepository;
    private readonly IRepository<User> _userRepository;
    private readonly IMapper _mapper;

    public ProjectService(IRepository<Project> projectRepository, IProjectRepository projectSpecificRepository, IRepository<ProjectMember> projectMemberRepository, IRepository<User> userRepository, IMapper mapper)
    {
        _projectRepository = projectRepository;
        _projectSpecificRepository = projectSpecificRepository;
        _projectMemberRepository = projectMemberRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProjectDto>> GetProjectsAsync(int userId)
    {
        var projects = await _projectSpecificRepository
            .GetProjectsByUserIdAsync(userId);

        return _mapper.Map<IEnumerable<ProjectDto>>(projects);
    }

    public async Task<ProjectDto?> GetProjectByIdAsync(int id, int userId)
    {
        var project = await _projectRepository.GetByIdAsync(id);

        if (project == null)
        {
            return null;
        }

        var isMember = await _projectSpecificRepository.IsUserMemberAsync(id, userId);

        if (!isMember)
        {
            throw new UnauthorizedAccessException(
                "You are not a member of this project.");
        }

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto projectDto, int userId)
    {
        var project = _mapper.Map<Project>(projectDto);

        await _projectRepository.AddAsync(project);
        await _projectRepository.SaveAsync();

        var projectMember = new ProjectMember
        {
            ProjectId = project.Id,
            UserId = userId
        };

        await _projectMemberRepository.AddAsync(projectMember);
        await _projectMemberRepository.SaveAsync();

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<ProjectDto?> UpdateProjectAsync(int id, CreateProjectDto projectDto, int userId)
    {
        var project = await _projectRepository.GetByIdAsync(id);

        if (project == null)
        {
            return null;
        }

        var isMember = await _projectSpecificRepository.IsUserMemberAsync(id, userId);

        if (!isMember)
        {
            throw new UnauthorizedAccessException(
                "You are not a member of this project.");
        }

        _mapper.Map(projectDto, project);

        _projectRepository.Update(project);
        await _projectRepository.SaveAsync();

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<bool> DeleteProjectAsync(int id, int userId)
    {
        var project = await _projectRepository.GetByIdAsync(id);

        if (project == null)
        {
            return false;
        }

        var isMember = await _projectSpecificRepository.IsUserMemberAsync(id, userId);

        if (!isMember)
        {
            throw new UnauthorizedAccessException(
                "You are not a member of this project.");
        }

        _projectRepository.Delete(project);
        await _projectRepository.SaveAsync();

        return true;
    }

    public async Task<IEnumerable<TaskDto>> GetProjectTasksAsync(int projectId, int userId)
    {
        var project = await _projectRepository.GetByIdAsync(projectId);

        if (project == null)
        {
            return Enumerable.Empty<TaskDto>();
        }

        var isMember = await _projectSpecificRepository.IsUserMemberAsync(projectId, userId);

        if (!isMember)
        {
            throw new UnauthorizedAccessException(
                "You are not a member of this project.");
        }

        var tasks = await _projectSpecificRepository.GetTasksByProjectIdAsync(projectId);

        return _mapper.Map<IEnumerable<TaskDto>>(tasks);
    }
    public async Task<IEnumerable<ProjectMemberDto>> GetProjectMembersAsync(int projectId, int userId)
    {
        var project = await _projectRepository.GetByIdAsync(projectId);

        if (project == null)
        {
            return Enumerable.Empty<ProjectMemberDto>();
        }

        var isMember = await _projectSpecificRepository.IsUserMemberAsync(projectId, userId);

        if (!isMember)
        {
            throw new UnauthorizedAccessException(
                "You are not a member of this project.");
        }

        var members = await _projectSpecificRepository.GetMembersAsync(projectId);

        return _mapper.Map<IEnumerable<ProjectMemberDto>>(members);
    }

    public async Task<bool> AddProjectMemberAsync(int projectId, int memberUserId, int userId)
    {
        var project = await _projectRepository.GetByIdAsync(projectId);

        if (project == null)
        {
            return false;
        }

        var isMember = await _projectSpecificRepository.IsUserMemberAsync(projectId, userId);

        if (!isMember)
        {
            throw new UnauthorizedAccessException(
                "You are not a member of this project.");
        }

        var user = await _userRepository.GetByIdAsync(memberUserId);

        if (user == null)
        {
            return false;
        }

        return await _projectSpecificRepository.AddMemberAsync(
            projectId,
            memberUserId);
    }

    public async Task<bool> RemoveProjectMemberAsync(int projectId, int memberUserId, int userId)
    {
        var project = await _projectRepository.GetByIdAsync(projectId);

        if (project == null)
        {
            return false;
        }

        var isMember = await _projectSpecificRepository.IsUserMemberAsync(projectId, userId);

        if (!isMember)
        {
            throw new UnauthorizedAccessException(
                "You are not a member of this project.");
        }

        return await _projectSpecificRepository.RemoveMemberAsync(
            projectId,
            memberUserId);
    }
}