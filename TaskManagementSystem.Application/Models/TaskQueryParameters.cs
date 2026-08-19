namespace TaskManagementSystem.Application.Models;

public class TaskQueryParameters
{
    public string? Search { get; set; }
    public int? Status { get; set; }
    public int? Priority { get; set; }
    public DateTime? DueDateFrom { get; set; }
    public DateTime? DueDateTo { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public string? SortBy { get; set; }
    public bool Descending { get; set; }
}