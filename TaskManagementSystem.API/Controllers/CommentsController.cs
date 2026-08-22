using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Application.DTOs.Comment;
using TaskManagementSystem.Application.Interfaces.Services;

namespace TaskManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[Tags("Comments")]

public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet("task/{taskId:int}")]
    [ProducesResponseType(200, Type = typeof(IEnumerable<CommentDto>))]
    [ProducesResponseType(403)]
    public async Task<IActionResult> GetCommentsByTaskId(int taskId)
    {
        var userId = GetCurrentUserId();

        var comments = await _commentService.GetCommentsByTaskIdAsync(
            taskId,
            userId);

        return Ok(comments);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(200, Type = typeof(CommentDto))]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> GetComment(int id)
    {
        var userId = GetCurrentUserId();

        var comment = await _commentService.GetCommentByIdAsync(id, userId);

        if (comment == null)
        {
            return NotFound();
        }

        return Ok(comment);
    }

    [HttpPost]
    [ProducesResponseType(201, Type = typeof(CommentDto))]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> CreateComment([FromBody] CreateCommentDto commentDto)
    {
        var userId = GetCurrentUserId();

        try
        {
            var comment = await _commentService.CreateCommentAsync(
                commentDto,
                userId);

            return CreatedAtAction(
                nameof(GetComment),
                new { id = comment.Id },
                comment);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var userId = GetCurrentUserId();

        var deleted = await _commentService.DeleteCommentAsync(id, userId);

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
}