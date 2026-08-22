using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Enums;
using TaskEntity = TaskManagementSystem.Domain.Entities.Task;
using TaskStatus = TaskManagementSystem.Domain.Enums.TaskStatus;

namespace TaskManagementSystem.Infrastructure.Data;

public static class DataSeeder
{
    public static void Seed(TaskManagementDbContext context)
    {
        SeedUsers(context);
        SeedProjects(context);
        SeedLabels(context);

        SeedProjectMembers(context);
        SeedTasks(context);
        SeedComments(context);
        SeedTaskLabels(context);

        TestDataSeeder.Seed(context);
    }

    private static void SeedUsers(TaskManagementDbContext context)
    {
        if (context.Users.Any())
            return;

        context.Users.AddRange(
            new User
            {
                Name = "John Doe",
                Email = "john@example.com",
                PasswordHash = "hashed-password-1"
            },
            new User
            {
                Name = "Jane Smith",
                Email = "jane@example.com",
                PasswordHash = "hashed-password-2"
            });

        context.SaveChanges();
    }

    private static void SeedProjects(TaskManagementDbContext context)
    {
        if (context.Projects.Any())
            return;

        context.Projects.AddRange(
            new Project
            {
                Name = "Task Management System",
                Description = "Project for managing tasks and projects."
            },
            new Project
            {
                Name = "API Development",
                Description = "Backend API development project."
            });

        context.SaveChanges();
    }

    private static void SeedLabels(TaskManagementDbContext context)
    {
        if (context.Labels.Any())
            return;

        context.Labels.AddRange(
            new Label
            {
                Name = "Backend"
            },
            new Label
            {
                Name = "API"
            },
            new Label
            {
                Name = "Bug"
            });

        context.SaveChanges();
    }

    private static void SeedProjectMembers(TaskManagementDbContext context)
    {
        if (context.ProjectMembers.Any())
            return;

        var users = context.Users
            .OrderBy(u => u.Id)
            .Take(2)
            .ToList();

        var projects = context.Projects
            .OrderBy(p => p.Id)
            .Take(2)
            .ToList();

        if (users.Count < 2 || projects.Count < 2)
            return;

        context.ProjectMembers.AddRange(
            new ProjectMember
            {
                UserId = users[0].Id,
                ProjectId = projects[0].Id
            },
            new ProjectMember
            {
                UserId = users[1].Id,
                ProjectId = projects[0].Id
            },
            new ProjectMember
            {
                UserId = users[0].Id,
                ProjectId = projects[1].Id
            });

        context.SaveChanges();
    }

    private static void SeedTasks(TaskManagementDbContext context)
    {
        if (context.Tasks.Any())
            return;

        var users = context.Users
            .OrderBy(u => u.Id)
            .Take(2)
            .ToList();

        var projects = context.Projects
            .OrderBy(p => p.Id)
            .Take(1)
            .ToList();

        if (users.Count < 2 || projects.Count < 1)
            return;

        context.Tasks.AddRange(
            new TaskEntity
            {
                Title = "Implement Task API",
                Description = "Implement CRUD endpoints for tasks.",
                Priority = TaskPriority.High,
                Status = TaskStatus.Pending,
                EstimatedTime = TimeSpan.FromHours(4),
                DueDate = DateTime.UtcNow.AddDays(7),
                CreatedDate = DateTime.UtcNow,
                LastUpdatedDate = DateTime.UtcNow,
                ProjectId = projects[0].Id,
                CreatedByUserId = users[0].Id,
                AssignedToUserId = users[1].Id
            },
            new TaskEntity
            {
                Title = "Implement Authentication",
                Description = "Implement JWT authentication.",
                Priority = TaskPriority.Medium,
                Status = TaskStatus.InProgress,
                EstimatedTime = TimeSpan.FromHours(6),
                DueDate = DateTime.UtcNow.AddDays(10),
                CreatedDate = DateTime.UtcNow,
                LastUpdatedDate = DateTime.UtcNow,
                ProjectId = projects[0].Id,
                CreatedByUserId = users[0].Id,
                AssignedToUserId = users[1].Id
            });

        context.SaveChanges();
    }

    private static void SeedComments(TaskManagementDbContext context)
    {
        if (context.Comments.Any())
            return;

        var tasks = context.Tasks
            .OrderBy(t => t.Id)
            .Take(2)
            .ToList();

        var users = context.Users
            .OrderBy(u => u.Id)
            .Take(2)
            .ToList();

        if (tasks.Count < 2 || users.Count < 2)
            return;

        context.Comments.AddRange(
            new Comment
            {
                Content = "Started working on this task.",
                CreatedDate = DateTime.UtcNow,
                TaskId = tasks[0].Id,
                UserId = users[1].Id
            },
            new Comment
            {
                Content = "Authentication implementation is in progress.",
                CreatedDate = DateTime.UtcNow,
                TaskId = tasks[1].Id,
                UserId = users[0].Id
            });

        context.SaveChanges();
    }

    private static void SeedTaskLabels(TaskManagementDbContext context)
    {
        if (context.TaskLabels.Any())
            return;

        var tasks = context.Tasks
            .OrderBy(t => t.Id)
            .Take(2)
            .ToList();

        var labels = context.Labels
            .OrderBy(l => l.Id)
            .Take(2)
            .ToList();

        if (tasks.Count < 2 || labels.Count < 2)
            return;

        context.TaskLabels.AddRange(
            new TaskLabel
            {
                TaskId = tasks[0].Id,
                LabelId = labels[0].Id
            },
            new TaskLabel
            {
                TaskId = tasks[0].Id,
                LabelId = labels[1].Id
            },
            new TaskLabel
            {
                TaskId = tasks[1].Id,
                LabelId = labels[0].Id
            });

        context.SaveChanges();
    }
}