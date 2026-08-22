using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Application.DTOs.Labels;
using TaskManagementSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
namespace TaskManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[Tags("Labels")]

public class LabelsController : ControllerBase
{
    private readonly ILabelService _labelService;

    public LabelsController(ILabelService labelService)
    {
        _labelService = labelService;
    }

    [HttpGet]
    [ProducesResponseType(200, Type = typeof(IEnumerable<LabelDto>))]
    public async Task<IActionResult> GetLabels()
    {
        var labels = await _labelService.GetLabelsAsync();

        return Ok(labels);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(200, Type = typeof(LabelDto))]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetLabel(int id)
    {
        var label = await _labelService.GetLabelByIdAsync(id);

        if (label == null)
        {
            return NotFound();
        }

        return Ok(label);
    }

    [HttpPost]
    [ProducesResponseType(201, Type = typeof(LabelDto))]
    [ProducesResponseType(409)]
    public async Task<IActionResult> CreateLabel([FromBody] CreateLabelDto labelDto)
    {
        try
        {
            var label = await _labelService.CreateLabelAsync(labelDto);

            return CreatedAtAction(nameof(GetLabel), new { id = label.Id }, label);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(200, Type = typeof(LabelDto))]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> UpdateLabel(int id, [FromBody] CreateLabelDto labelDto)
    {
        try
        {
            var label = await _labelService.UpdateLabelAsync(id, labelDto);

            if (label == null)
            {
                return NotFound();
            }

            return Ok(label);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> DeleteLabel(int id)
    {
        var deleted = await _labelService.DeleteLabelAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}