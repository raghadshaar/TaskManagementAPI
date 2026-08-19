using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagementSystem.Domain.Entities;
namespace TaskManagementSystem.Infrastructure.Persistence.Configurations;
public class TaskLabelConfiguration : IEntityTypeConfiguration<TaskLabel>
{
    public void Configure(EntityTypeBuilder<TaskLabel> builder)
    {
        builder.HasIndex(tl => new { tl.TaskId, tl.LabelId })
            .IsUnique();
    }
}