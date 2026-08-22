using AutoMapper;
using TaskManagementSystem.Application.DTOs.Label;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Mappings;

public class LabelProfile : Profile
{
    public LabelProfile()
    {
        CreateMap<Label, LabelDto>();
        CreateMap<CreateLabelDto, Label>();
    }
}