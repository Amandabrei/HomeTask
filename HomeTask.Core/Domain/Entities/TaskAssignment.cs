using HomeTask.HomeTask.Core.Enums;

namespace HomeTask.Core.Domain.Entities
{
    public class TaskAssignment
    {
        public Guid Id { get; set; }
        public Guid TaskListId { get; set; }
        public Guid FamilyMemberId { get; set; }
        public DateTime AssignedAt { get; set; }
        public DateOnly DueDate { get; set; }
        public TaskState Status { get; set; }
        public DateTime? CompletedAt { get; set; }

        public TaskAssignment()
        {
        }

        public TaskAssignment(Guid taskListId, Guid familyMemberId, DateOnly dueDate)
        {
            Id = Guid.NewGuid();
            TaskListId = taskListId;
            FamilyMemberId = familyMemberId;
            AssignedAt = DateTime.UtcNow;
            DueDate = dueDate;
            Status = TaskState.Pending;
            CompletedAt = null;
        }
    }
}
