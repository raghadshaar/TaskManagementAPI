using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Application.DTOs.Projects;
using TaskManagementSystem.Application.DTOs.Tasks;
using TaskManagementSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
namespace TaskManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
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
        var projects = await _projectService.GetProjectsAsync();

        return Ok(projects);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(200, Type = typeof(ProjectDto))]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetProject(int id)
    {
        var project = await _projectService.GetProjectByIdAsync(id);

        if (project == null)
        {
            return NotFound();
        }

        return Ok(project);
    }

    [HttpGet("{id:int}/tasks")]
    [ProducesResponseType(200, Type = typeof(IEnumerable<TaskDto>))]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetProjectTasks(int id)
    {
        var project = await _projectService.GetProjectByIdAsync(id);

        if (project == null)
        {
            return NotFound();
        }

        var tasks = await _projectService.GetProjectTasksAsync(id);

        return Ok(tasks);
    }

    [HttpPost]
    [ProducesResponseType(201, Type = typeof(ProjectDto))]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CreateProject(
        [FromBody] CreateProjectDto projectDto)
    {
        var project = await _projectService.CreateProjectAsync(projectDto);

        return CreatedAtAction(
            nameof(GetProject),
            new { id = project.Id },
            project);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(200, Type = typeof(ProjectDto))]
    [ProducesResponseType(404)]
    public async Task<IActionResult> UpdateProject(
        int id,
        [FromBody] CreateProjectDto projectDto)
    {
        var project = await _projectService.UpdateProjectAsync(id, projectDto);

        if (project == null)
        {
            return NotFound();
        }

        return Ok(project);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var deleted = await _projectService.DeleteProjectAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}