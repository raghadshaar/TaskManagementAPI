using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.Interfaces.Repositories;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Infrastructure.Data;
using Task = TaskManagementSystem.Domain.Entities.Task;

namespace TaskManagementSystem.Infrastructure.Repositories;

public class ProjectRepository : Repository<Project>, IProjectRepository
{
    private readonly TaskManagementDbContext _context;

    public ProjectRepository(TaskManagementDbContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Task>> GetTasksByProjectIdAsync(int projectId)
    {
        return await _context.Tasks
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();
    }
    public async Task<bool> IsUserMemberAsync(int projectId, int userId)
    {
        return await _context.ProjectMembers
            .AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);
    }
    public async Task<IEnumerable<Project>> GetProjectsByUserIdAsync(int userId)
    {
        return await _context.Projects
            .Where(p => p.ProjectMembers.Any(pm => pm.UserId == userId))
            .ToListAsync();
    }
    public async Task<IEnumerable<ProjectMember>> GetMembersAsync(int projectId)
    {
        return await _context.ProjectMembers
            .Where(pm => pm.ProjectId == projectId)
            .Include(pm => pm.User)
            .ToListAsync();
    }
    public async Task<bool> AddMemberAsync(int projectId, int userId)
    {
        var exists = await _context.ProjectMembers
            .AnyAsync(pm =>
                pm.ProjectId == projectId &&
                pm.UserId == userId);

        if (exists)
        {
            return false;
        }

        await _context.ProjectMembers.AddAsync(new ProjectMember
        {
            ProjectId = projectId,
            UserId = userId
        });

        return await _context.SaveChangesAsync() > 0;
    }
    public async Task<bool> RemoveMemberAsync(int projectId, int userId)
    {
        var member = await _context.ProjectMembers
            .FirstOrDefaultAsync(pm =>
                pm.ProjectId == projectId &&
                pm.UserId == userId);

        if (member == null)
        {
            return false;
        }

        _context.ProjectMembers.Remove(member);

        await _context.SaveChangesAsync();

        return true;
    }
}