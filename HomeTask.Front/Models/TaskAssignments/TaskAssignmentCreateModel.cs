namespace HomeTask.Front.Models.TaskAssignments
{
    public class TaskAssignmentCreateModel
    {
        public Guid TaskListId { get; set; }
        public Guid FamilyMemberId { get; set; }
    }
}
