using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Application.DTOs.Projects;
using TaskManagementSystem.Application.DTOs.Tasks;
using TaskManagementSystem.Application.Interfaces.Services;

namespace TaskManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[Tags("Projects")]

public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet]
    [ProducesResponseType(200, Type = typeof(IEnumerable<ProjectDto>))]
    public async Task<IActionResult> GetProjects()
    {
        var userId = GetCurrentUserId();

        var projects = await _projectService.GetProjectsAsync(userId);

        return Ok(projects);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(200, Type = typeof(ProjectDto))]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> GetProject(int id)
    {
        var userId = GetCurrentUserId();

        var project = await _projectService.GetProjectByIdAsync(id, userId);

        if (project == null)
        {
            return NotFound();
        }

        return Ok(project);
    }

    [HttpGet("{id:int}/tasks")]
    [ProducesResponseType(200, Type = typeof(IEnumerable<TaskDto>))]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> GetProjectTasks(int id)
    {
        var userId = GetCurrentUserId();

        var project = await _projectService.GetProjectByIdAsync(id, userId);

        if (project == null)
        {
            return NotFound();
        }

        var tasks = await _projectService.GetProjectTasksAsync(id, userId);

        return Ok(tasks);
    }

    [HttpPost]
    [ProducesResponseType(201, Type = typeof(ProjectDto))]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectDto projectDto)
    {
        var userId = GetCurrentUserId();

        var project = await _projectService.CreateProjectAsync(projectDto, userId);

        return CreatedAtAction(
            nameof(GetProject),
            new { id = project.Id },
            project);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(200, Type = typeof(ProjectDto))]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> UpdateProject(int id, [FromBody] CreateProjectDto projectDto)
    {
        var userId = GetCurrentUserId();

        var project = await _projectService.UpdateProjectAsync(
            id,
            projectDto,
            userId);

        if (project == null)
        {
            return NotFound();
        }

        return Ok(project);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var userId = GetCurrentUserId();

        var deleted = await _projectService.DeleteProjectAsync(id, userId);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user identity.");
        }

        return userId;
    }
    [HttpGet("{id:int}/members")]
    [ProducesResponseType(200, Type = typeof(IEnumerable<ProjectMemberDto>))]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> GetProjectMembers(int id)
    {
        var userId = GetCurrentUserId();

        var members = await _projectService.GetProjectMembersAsync(id, userId);

        return Ok(members);
    }

    [HttpPost("{projectId:int}/members/{userId:int}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> AddProjectMember(int projectId, int userId)
    {
        var currentUserId = GetCurrentUserId();

        var added = await _projectService.AddProjectMemberAsync(
            projectId,
            userId,
            currentUserId);

        if (!added)
        {
            return NotFound();
        }

        return Ok(new { message = "User added to project successfully." });
    }

    [HttpDelete("{projectId:int}/members/{userId:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> RemoveProjectMember(int projectId, int userId)
    {
        var currentUserId = GetCurrentUserId();

        var removed = await _projectService.RemoveProjectMemberAsync(
            projectId,
            userId,
            currentUserId);

        if (!removed)
        {
            return NotFound();
        }

        return NoContent();
    }
}