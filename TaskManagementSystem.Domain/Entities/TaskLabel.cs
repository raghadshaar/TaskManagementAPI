namespace TaskManagementSystem.Domain.Entities;

public class TaskLabel
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public Task Task { get; set; } = null!;
    public int LabelId { get; set; }
    public Label Label { get; set; } = null!;
}