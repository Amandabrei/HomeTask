namespace HomeTask.Front.Models.TaskAssignments
{
    public class TaskAssignmentUpdateModel
    {
        public Guid TaskListId { get; set; }
        public Guid FamilyMemberId { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
