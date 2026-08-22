using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Enums;
using TaskEntity = TaskManagementSystem.Domain.Entities.Task;
using TaskStatus = TaskManagementSystem.Domain.Enums.TaskStatus;

namespace TaskManagementSystem.Infrastructure.Data;

public static class TestDataSeeder
{
    public static void Seed(TaskManagementDbContext context)
    {
        SeedProjectMembers(context);
        SeedTasks(context);
        SeedComments(context);
        SeedTaskLabels(context);
    }

    private static void SeedProjectMembers(TaskManagementDbContext context)
    {
        var alice = context.Users.FirstOrDefault(u => u.Id == 5);
        var bob = context.Users.FirstOrDefault(u => u.Id == 4);

        if (alice == null || bob == null)
            return;

        var projects = context.Projects
            .OrderBy(p => p.Id)
            .Take(2)
            .ToList();

        if (projects.Count < 2)
            return;

        var memberships = new[]
        {
            new { UserId = alice.Id, ProjectId = projects[0].Id },
            new { UserId = alice.Id, ProjectId = projects[1].Id },
            new { UserId = bob.Id, ProjectId = projects[0].Id },
            new { UserId = bob.Id, ProjectId = projects[1].Id }
        };

        foreach (var membership in memberships)
        {
            var exists = context.ProjectMembers.Any(pm =>
                pm.UserId == membership.UserId &&
                pm.ProjectId == membership.ProjectId);

            if (!exists)
            {
                context.ProjectMembers.Add(new ProjectMember
                {
                    UserId = membership.UserId,
                    ProjectId = membership.ProjectId
                });
            }
        }

        context.SaveChanges();
    }

    private static void SeedTasks(TaskManagementDbContext context)
    {
        // Prevent creating the test data more than once.
        if (context.Tasks.Any(t => t.Title.StartsWith("Seed Test Task")))
            return;

        var alice = context.Users.FirstOrDefault(u => u.Id == 5);
        var bob = context.Users.FirstOrDefault(u => u.Id == 4);

        if (alice == null || bob == null)
            return;

        var projects = context.Projects
            .OrderBy(p => p.Id)
            .Take(2)
            .ToList();

        if (projects.Count < 2)
            return;

        var tasks = new List<TaskEntity>();

        var priorities = new[]
        {
            TaskPriority.Low,
            TaskPriority.Medium,
            TaskPriority.High
        };

        var statuses = new[]
        {
            TaskStatus.Pending,
            TaskStatus.InProgress,
            TaskStatus.Completed,
            TaskStatus.Cancelled
        };

        for (int i = 1; i <= 100; i++)
        {
            var createdByUser = i % 2 == 0 ? alice : bob;
            var assignedToUser = i % 2 == 0 ? bob : alice;

            var project = projects[i % projects.Count];

            var priority = priorities[i % priorities.Length];

            var status = statuses[i % statuses.Length];

            var createdDate = DateTime.UtcNow.AddDays(-(i % 60));

            DateTime dueDate;

            // Create a mixture of overdue and future tasks.
            if (i % 5 == 0)
            {
                dueDate = DateTime.UtcNow.AddDays(-(i % 15 + 1));
            }
            else
            {
                dueDate = DateTime.UtcNow.AddDays(i % 30 + 1);
            }

            tasks.Add(new TaskEntity
            {
                Title = $"Seed Test Task {i}",
                Description = $"Test task number {i} for filtering, sorting and pagination.",
                Priority = priority,
                Status = status,
                EstimatedTime = TimeSpan.FromHours((i % 8) + 1),
                DueDate = dueDate,
                CreatedDate = createdDate,
                LastUpdatedDate = createdDate.AddHours(1),
                ProjectId = project.Id,
                CreatedByUserId = createdByUser.Id,
                AssignedToUserId = assignedToUser.Id
            });
        }

        context.Tasks.AddRange(tasks);
        context.SaveChanges();
    }

    private static void SeedComments(TaskManagementDbContext context)
    {
        if (context.Comments.Any(c =>
                c.Content.StartsWith("Seed Test Comment")))
            return;

        var alice = context.Users.FirstOrDefault(u => u.Id == 5);
        var bob = context.Users.FirstOrDefault(u => u.Id == 4);

        if (alice == null || bob == null)
            return;

        var tasks = context.Tasks
            .Where(t => t.Title.StartsWith("Seed Test Task"))
            .OrderBy(t => t.Id)
            .ToList();

        if (!tasks.Any())
            return;

        var comments = new List<Comment>();

        // Add comments to the first 50 test tasks.
        for (int i = 0; i < Math.Min(50, tasks.Count); i++)
        {
            var task = tasks[i];

            var user = i % 2 == 0 ? alice : bob;

            comments.Add(new Comment
            {
                Content = $"Seed Test Comment {i + 1} for task {i + 1}.",
                CreatedDate = DateTime.UtcNow.AddDays(-(i % 30)),
                TaskId = task.Id,
                UserId = user.Id
            });
        }

        context.Comments.AddRange(comments);
        context.SaveChanges();
    }

    private static void SeedTaskLabels(TaskManagementDbContext context)
    {
        var tasks = context.Tasks
            .Where(t => t.Title.StartsWith("Seed Test Task"))
            .OrderBy(t => t.Id)
            .ToList();

        var labels = context.Labels
            .OrderBy(l => l.Id)
            .ToList();

        if (!tasks.Any() || labels.Count == 0)
            return;

        var taskLabels = new List<TaskLabel>();

        for (int i = 0; i < tasks.Count; i++)
        {
            var task = tasks[i];

            // Use the numeric loop index instead of Task.Id.
            var firstLabel = labels[i % labels.Count];

            if (!context.TaskLabels.Any(tl =>
                    tl.TaskId == task.Id &&
                    tl.LabelId == firstLabel.Id))
            {
                taskLabels.Add(new TaskLabel
                {
                    TaskId = task.Id,
                    LabelId = firstLabel.Id
                });
            }

            // Add a second label to every third task.
            if (i % 3 == 0 && labels.Count > 1)
            {
                var secondLabel = labels[(i + 1) % labels.Count];

                if (secondLabel.Id != firstLabel.Id &&
                    !context.TaskLabels.Any(tl =>
                        tl.TaskId == task.Id &&
                        tl.LabelId == secondLabel.Id))
                {
                    taskLabels.Add(new TaskLabel
                    {
                        TaskId = task.Id,
                        LabelId = secondLabel.Id
                    });
                }
            }
        }

        if (taskLabels.Count > 0)
        {
            context.TaskLabels.AddRange(taskLabels);
            context.SaveChanges();
        }
    }
}