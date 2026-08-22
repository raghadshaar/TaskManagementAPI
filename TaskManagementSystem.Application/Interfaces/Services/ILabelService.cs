using TaskManagementSystem.Application.DTOs.Labels;

namespace TaskManagementSystem.Application.Interfaces.Services;

public interface ILabelService
{
    Task<IEnumerable<LabelDto>> GetLabelsAsync();

    Task<LabelDto?> GetLabelByIdAsync(int id);

    Task<LabelDto> CreateLabelAsync(CreateLabelDto labelDto);

    Task<LabelDto?> UpdateLabelAsync(int id, CreateLabelDto labelDto);

    Task<bool> DeleteLabelAsync(int id);
}