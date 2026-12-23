namespace HomeTask.Front.Models.Tasks
{
    public class TaskListResponseModel
    {
        public Guid Id { get; set; }
        public string NameTask { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}