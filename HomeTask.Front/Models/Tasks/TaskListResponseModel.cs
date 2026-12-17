namespace HomeTask.Front.Models.Tasks
{
    public enum TaskState
    {
        Pending,
        InProgress,
        Completed,
        Canceled
    }

    public class TaskListResponseModel
    {
        public Guid Id { get; set; }
        public string NameTask { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateOnly DueDate { get; set; }
        public TaskState Status { get; set; }
        public bool IsActive { get; set; }
    }
}
