using HomeTask.HomeTask.Core.Enums;

namespace HomeTask.Core.Models.Responses
{
    public class TaskAssignmentPagedItem
    {
        public Guid Id { get; set; }
        public Guid TaskListId { get; set; }
        public Guid FamilyMemberId { get; set; }

        public DateTime AssignedAt { get; set; }
        public DateOnly DueDate { get; set; }
        public TaskState Status { get; set; }
        public DateTime? CompletedAt { get; set; }

        public string? TaskName { get; set; }
        public string? TaskDescription { get; set; }

        public string? FamilyMemberName { get; set; }
        public string FamilyMemberWhatsapp { get; set; } = string.Empty;
    }
}