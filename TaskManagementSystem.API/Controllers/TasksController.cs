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
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var task = await _taskService.CreateTaskAsync(taskDto, userId);

        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(200, Type = typeof(TaskDto))]
    [ProducesResponseType(404)]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskDto updatedTask)
    {
        var task = await _taskService.UpdateTaskAsync(id, updatedTask);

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
        var deleted = await _taskService.DeleteTaskAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet("{taskId:int}/labels")]
    [ProducesResponseType(200, Type = typeof(IEnumerable<LabelDto>))]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetTaskLabels(int taskId)
    {
        var task = await _taskService.GetTaskByIdAsync(taskId);

        if (task == null)
        {
            return NotFound();
        }

        var labels = await _taskService.GetTaskLabelsAsync(taskId);

        return Ok(labels);
    }

    [HttpPost("{taskId:int}/labels/{labelId:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> AddLabelToTask(int taskId, int labelId)
    {
        var added = await _taskService.AddLabelToTaskAsync(taskId, labelId);

        if (!added)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{taskId:int}/labels/{labelId:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> RemoveLabelFromTask(int taskId, int labelId)
    {
        var removed = await _taskService.RemoveLabelFromTaskAsync(taskId, labelId);

        if (!removed)
        {
            return NotFound();
        }

        return NoContent();
    }
}