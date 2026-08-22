using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Application.DTOs.Labels;

public class CreateLabelDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}