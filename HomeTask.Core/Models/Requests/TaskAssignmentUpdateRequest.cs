using HomeTask.HomeTask.Core.Enums;

namespace HomeTask.HomeTask.Api.DTOs.Requests
{
    public class TaskAssignmentUpdateRequest
    {
        public Guid TaskListId { get; set; }
        public Guid FamilyMemberId { get; set; }
        public DateOnly DueDate { get; set; }
        public TaskState Status { get; set; }
    }
}