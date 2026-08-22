using AutoMapper;
using TaskManagementSystem.Application.DTOs.Labels;
using TaskManagementSystem.Application.Interfaces.Repositories;
using TaskManagementSystem.Application.Interfaces.Services;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Services;

public class LabelService : ILabelService
{
    private readonly ILabelRepository _labelRepository;
    private readonly IMapper _mapper;

    public LabelService(
        ILabelRepository labelRepository,
        IMapper mapper)
    {
        _labelRepository = labelRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<LabelDto>> GetLabelsAsync()
    {
        var labels = await _labelRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<LabelDto>>(labels);
    }

    public async Task<LabelDto?> GetLabelByIdAsync(int id)
    {
        var label = await _labelRepository.GetByIdAsync(id);

        return label == null
            ? null
            : _mapper.Map<LabelDto>(label);
    }

    public async Task<LabelDto> CreateLabelAsync(CreateLabelDto labelDto)
    {
        var existingLabel = await _labelRepository.GetByNameAsync(labelDto.Name);

        if (existingLabel != null)
        {
            throw new InvalidOperationException("A label with the same name already exists.");
        }

        var label = _mapper.Map<Label>(labelDto);

        await _labelRepository.AddAsync(label);
        await _labelRepository.SaveAsync();

        return _mapper.Map<LabelDto>(label);
    }

    public async Task<LabelDto?> UpdateLabelAsync(int id, CreateLabelDto labelDto)
    {
        var label = await _labelRepository.GetByIdAsync(id);

        if (label == null)
        {
            return null;
        }

        var existingLabel = await _labelRepository.GetByNameAsync(labelDto.Name);

        if (existingLabel != null && existingLabel.Id != id)
        {
            throw new InvalidOperationException(
                "A label with the same name already exists.");
        }

        _mapper.Map(labelDto, label);

        _labelRepository.Update(label);
        await _labelRepository.SaveAsync();

        return _mapper.Map<LabelDto>(label);
    }

    public async Task<bool> DeleteLabelAsync(int id)
    {
        var label = await _labelRepository.GetByIdAsync(id);

        if (label == null)
        {
            return false;
        }

        _labelRepository.Delete(label);
        await _labelRepository.SaveAsync();

        return true;
    }
}