namespace HomeTask.Front.Models.Dashboard;

public class DashboardViewModel
{
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int PendingTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int CanceledTasks { get; set; }

    public int TotalFamilyMembers { get; set; }

    public Dictionary<string, int> TasksByStatus { get; set; } = [];

    public Dictionary<string, int> TasksByFamilyMember { get; set; } = [];
}