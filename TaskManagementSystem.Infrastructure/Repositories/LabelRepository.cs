using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.Interfaces.Repositories;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Infrastructure.Data;

namespace TaskManagementSystem.Infrastructure.Repositories;

public class LabelRepository : Repository<Label>, ILabelRepository
{
    public LabelRepository(TaskManagementDbContext context)
        : base(context)
    {
    }

    public async Task<Label?> GetByNameAsync(string name)
    {
        return await _dbSet
            .FirstOrDefaultAsync(l => l.Name == name);
    }
}