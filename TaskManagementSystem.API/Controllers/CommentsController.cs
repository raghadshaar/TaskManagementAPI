using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Application.DTOs.Comment;
using TaskManagementSystem.Application.Interfaces.Services;

namespace TaskManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet("task/{taskId:int}")]
    [ProducesResponseType(200, Type = typeof(IEnumerable<CommentDto>))]
    public async Task<IActionResult> GetCommentsByTaskId(int taskId)
    {
        var comments = await _commentService.GetCommentsByTaskIdAsync(taskId);

        return Ok(comments);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(200, Type = typeof(CommentDto))]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetComment(int id)
    {
        var comment = await _commentService.GetCommentByIdAsync(id);

        if (comment == null)
        {
            return NotFound();
        }

        return Ok(comment);
    }

    [HttpPost]
    [ProducesResponseType(201, Type = typeof(CommentDto))]
    [ProducesResponseType(404)]
    public async Task<IActionResult> CreateComment([FromBody] CreateCommentDto commentDto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        try
        {
            var comment = await _commentService.CreateCommentAsync(commentDto, userId);

            return CreatedAtAction(nameof(GetComment), new { id = comment.Id }, comment);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var deleted = await _commentService.DeleteCommentAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}