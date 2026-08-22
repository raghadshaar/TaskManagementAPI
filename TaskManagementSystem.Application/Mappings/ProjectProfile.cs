using AutoMapper;
using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Application.DTOs.Projects;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Mappings;

public class ProjectProfile : Profile
{
    public ProjectProfile()
    {
        CreateMap<Project, ProjectDto>();
        CreateMap<CreateProjectDto, Project>();
        CreateMap<ProjectMember, ProjectMemberDto>()
    .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
    .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.User.Name))
    .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email));
    }
}