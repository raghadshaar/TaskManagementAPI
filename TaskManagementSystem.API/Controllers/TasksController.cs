using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Application.DTOs.Labels;
using TaskManagementSystem.Application.DTOs.Tasks;
using TaskManagementSystem.Application.Interfaces.Services;
using TaskManagementSystem.Application.Models;
using TaskStatus = TaskManagementSystem.Domain.Enums.TaskStatus;

namespace TaskManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[Tags("Tasks")]

public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    [ProducesResponseType(200, Type = typeof(IEnumerable<TaskDto>))]
    public async Task<IActionResult> GetTasks([FromQuery] TaskQueryParameters parameters)
    {
        var userId = GetCurrentUserId();

        var tasks = await _taskService.GetTasksAsync(parameters, userId);

        return Ok(tasks);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(200, Type = typeof(TaskDto))]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> GetTask(int id)
    {
        var userId = GetCurrentUserId();

        var task = await _taskService.GetTaskByIdAsync(id, userId);

        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpPost]
    [ProducesResponseType(201, Type = typeof(TaskDto))]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto taskDto)
    {
        var userId = GetCurrentUserId();

        var task = await _taskService.CreateTaskAsync(taskDto, userId);

        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(200, Type = typeof(TaskDto))]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskDto updatedTask)
    {
        var userId = GetCurrentUserId();

        var task = await _taskService.UpdateTaskAsync(id, updatedTask, userId);

        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(200, Type = typeof(TaskDto))]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] TaskStatus newStatus)
    {
        try
        {
            var userId = GetCurrentUserId();

            var task = await _taskService.UpdateStatusAsync(id, newStatus, userId);

            if (task == null)
            {
                return NotFound();
            }

            return Ok(task);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var userId = GetCurrentUserId();

        var deleted = await _taskService.DeleteTaskAsync(id, userId);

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
    [HttpGet("{id:int}/labels")]
    [ProducesResponseType(200, Type = typeof(IEnumerable<LabelDto>))]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> GetTaskLabels(int id)
    {
        var userId = GetCurrentUserId();

        var labels = await _taskService.GetTaskLabelsAsync(id, userId);

        return Ok(labels);
    }
    [HttpPost("{taskId:int}/labels/{labelId:int}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> AddLabelToTask(int taskId, int labelId)
    {
        var userId = GetCurrentUserId();

        var added = await _taskService.AddLabelToTaskAsync(
            taskId,
            labelId,
            userId);

        if (!added)
        {
            return NotFound();
        }

        return Ok(new { message = "Label added to task successfully." });
    }
    [HttpDelete("{taskId:int}/labels/{labelId:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> RemoveLabelFromTask(int taskId, int labelId)
    {
        var userId = GetCurrentUserId();

        var removed = await _taskService.RemoveLabelFromTaskAsync(
            taskId,
            labelId,
            userId);

        if (!removed)
        {
            return NotFound();
        }

        return NoContent();
    }
}