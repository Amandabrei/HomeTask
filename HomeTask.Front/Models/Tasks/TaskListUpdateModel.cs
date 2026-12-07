namespace HomeTask.Front.Models.Tasks
{
    public class TaskListUpdateModel
    {
        public string NameTask { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
    }
}
