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

    // GET: api/Comments/task/{taskId}
    [HttpGet("task/{taskId:int}", Order = 1)]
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

    // GET: api/Comments/{id}
    [HttpGet("{id:int}", Order = 2)]
    [ProducesResponseType(200, Type = typeof(CommentDto))]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetComment(int id)
    {
        var userId = GetCurrentUserId();

        var comment = await _commentService.GetCommentByIdAsync(
            id,
            userId);

        if (comment == null)
        {
            return NotFound();
        }

        return Ok(comment);
    }

    // POST: api/Comments
    [HttpPost(Order = 3)]
    [ProducesResponseType(201, Type = typeof(CommentDto))]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> CreateComment(
        [FromBody] CreateCommentDto commentDto)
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

    // DELETE: api/Comments/{id}
    [HttpDelete("{id:int}", Order = 4)]
    [ProducesResponseType(204)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var userId = GetCurrentUserId();

        var deleted = await _commentService.DeleteCommentAsync(
            id,
            userId);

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
            throw new UnauthorizedAccessException(
                "Invalid user identity.");
        }

        return userId;
    }
}