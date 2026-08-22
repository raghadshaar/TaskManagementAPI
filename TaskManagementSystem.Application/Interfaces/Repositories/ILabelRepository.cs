using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Interfaces.Repositories;

public interface ILabelRepository : IRepository<Label>
{
    Task<Label?> GetByNameAsync(string name);
}