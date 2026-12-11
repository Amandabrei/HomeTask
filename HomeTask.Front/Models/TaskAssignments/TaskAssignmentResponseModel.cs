
namespace HomeTask.Front.Models.TaskAssignments
{
    public class TaskAssignmentResponseModel
    {
        public Guid Id { get; set; }
        public Guid TaskListId { get; set; }
        public Guid FamilyMemberId { get; set; }
        public DateTime AssignedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public string? TaskName { get; set; }
        public string? TaskDescription { get; set; }
        public DateTime? TaskDueDate { get; set; }

        public string? FamilyMemberName { get; set; }
        public string FamilyMemberWhatsapp { get; set; } = string.Empty;
    }
}
