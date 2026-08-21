using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.Interfaces.Repositories;
using TaskManagementSystem.Application.Models;
using TaskManagementSystem.Infrastructure.Data;
using TaskEntity = TaskManagementSystem.Domain.Entities.Task;

namespace TaskManagementSystem.Infrastructure.Repositories;

public class TaskRepository : Repository<TaskEntity>, ITaskRepository
{
    public TaskRepository(TaskManagementDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<TaskEntity>> GetFilteredAsync(TaskQueryParameters parameters)
    {
        IQueryable<TaskEntity> query = _dbSet;

        query = ApplyFilters(query, parameters);
        query = ApplySorting(query, parameters);
        query = ApplyPagination(query, parameters);

        return await query.ToListAsync();
    }

    private static IQueryable<TaskEntity> ApplyFilters(IQueryable<TaskEntity> query, TaskQueryParameters parameters)
    {
        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            query = query.Where(t =>
                t.Title.Contains(parameters.Search) ||
                (t.Description != null &&
                 t.Description.Contains(parameters.Search)));
        }

        if (parameters.Status.HasValue)
        {
            query = query.Where(t => t.Status == parameters.Status.Value);
        }

        if (parameters.Priority.HasValue)
        {
            query = query.Where(t => t.Priority == parameters.Priority.Value);
        }

        if (parameters.DueDateFrom.HasValue)
        {
            query = query.Where(t => t.DueDate >= parameters.DueDateFrom.Value);
        }

        if (parameters.DueDateTo.HasValue)
        {
            query = query.Where(t => t.DueDate <= parameters.DueDateTo.Value);
        }

        return query;
    }

    private static IQueryable<TaskEntity> ApplySorting(IQueryable<TaskEntity> query, TaskQueryParameters parameters)
    {
        return parameters.SortBy?.ToLower() switch
        {
            "duedate" => parameters.Descending
                ? query.OrderByDescending(t => t.DueDate)
                : query.OrderBy(t => t.DueDate),

            "priority" => parameters.Descending
                ? query.OrderByDescending(t => t.Priority)
                : query.OrderBy(t => t.Priority),

            "createddate" => parameters.Descending
                ? query.OrderByDescending(t => t.CreatedDate)
                : query.OrderBy(t => t.CreatedDate),

            _ => query.OrderBy(t => t.CreatedDate)
        };
    }

    private static IQueryable<TaskEntity> ApplyPagination(IQueryable<TaskEntity> query, TaskQueryParameters parameters)
    {
        if (parameters.PageNumber.HasValue && parameters.PageSize.HasValue)
        {
            return query
                .Skip((parameters.PageNumber.Value - 1) * parameters.PageSize.Value)
                .Take(parameters.PageSize.Value);
        }

        return query;
    }
}