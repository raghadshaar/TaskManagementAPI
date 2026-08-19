using AutoMapper;
using TaskManagementSystem.Application.DTOs.Tasks;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Enums;
using Task = TaskManagementSystem.Domain.Entities.Task;
using TaskStatus = TaskManagementSystem.Domain.Enums.TaskStatus;

namespace TaskManagementSystem.Application.Mappings;
public class TaskProfile : Profile
{
    public TaskProfile()
    {
        CreateMap<CreateTaskDto, Task>();
        CreateMap<UpdateTaskDto, Task>();
        CreateMap<Task, TaskDto>()
            .ForMember(
                dest => dest.IsOverdue,
                opt => opt.MapFrom(src =>
                    src.DueDate < DateTime.UtcNow &&
                    src.Status != TaskStatus.Completed));
    }
}