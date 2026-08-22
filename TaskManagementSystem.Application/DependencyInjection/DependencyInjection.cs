using Microsoft.Extensions.DependencyInjection;
using TaskManagementSystem.Application.Interfaces.Services;
using TaskManagementSystem.Application.Services;

namespace TaskManagementSystem.Application.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICommentService, CommentService>();
        services.AddScoped<ILabelService, LabelService>();



        return services;
    }
}