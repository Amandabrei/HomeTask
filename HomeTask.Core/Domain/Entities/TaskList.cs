using HomeTask.HomeTask.Core.Enums;

namespace HomeTask.Core.Domain.Entities
{
    public class TaskList
    {
        public Guid Id { get; set; }
        public string NameTask { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateOnly DueDate { get; set; }
        public TaskState Status { get; set; }
        public bool IsActive { get; set; }

        public TaskList()
        {
        }

        public TaskList(string nameTask, string? description, DateOnly dueDate)
        {
            Id = Guid.NewGuid();
            NameTask = nameTask;
            Description = description;
            CreatedAt = DateTime.UtcNow;
            DueDate = dueDate;
            Status = TaskState.Pending;
            IsActive = true;
        }
    }
}
