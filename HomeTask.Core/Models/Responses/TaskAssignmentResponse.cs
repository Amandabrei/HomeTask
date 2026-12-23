using HomeTask.HomeTask.Core.Enums;

namespace HomeTask.HomeTask.Api.DTOs.Responses
{
    public class TaskAssignmentResponse
    {
        public Guid Id { get; set; }
        public Guid TaskListId { get; set; }
        public Guid FamilyMemberId { get; set; }
        public DateTime AssignedAt { get; set; }
        public DateOnly DueDate { get; set; }
        public TaskState Status { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
