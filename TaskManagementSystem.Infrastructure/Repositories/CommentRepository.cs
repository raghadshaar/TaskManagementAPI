using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.Interfaces.Repositories;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Infrastructure.Data;

namespace TaskManagementSystem.Infrastructure.Repositories;

public class CommentRepository : Repository<Comment>, ICommentRepository
{
    public CommentRepository(TaskManagementDbContext context)
        : base(context)
    {
    }

    public async Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId)
    {
        return await _dbSet
            .Where(c => c.TaskId == taskId)
            .OrderBy(c => c.CreatedDate)
            .ToListAsync();
    }
}