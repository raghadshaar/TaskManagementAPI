using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Application.DTOs.Tasks;
using TaskManagementSystem.Application.Interfaces.Services;
using TaskManagementSystem.Application.Models;
using TaskStatus = TaskManagementSystem.Domain.Enums.TaskStatus;

namespace TaskManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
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
        var tasks = await _taskService.GetTasksAsync(parameters);

        return Ok(tasks);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(200, Type = typeof(TaskDto))]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetTask(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);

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
        var createdByUserId = 1;

        var task = await _taskService.CreateTaskAsync(taskDto, createdByUserId);

        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(200, Type = typeof(TaskDto))]
    [ProducesResponseType(404)]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskDto updatedTask)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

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
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] TaskStatus newStatus)
    {
        try
        {
            var task = await _taskService.UpdateStatusAsync(id, newStatus);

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
    public async Task<IActionResult> DeleteTask(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var deleted = await _taskService.DeleteTaskAsync(id, userId);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}