using HomeTask.Front.Models.Dashboard;
using HomeTask.Front.Models.Tasks;
using HomeTask.Front.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeTask.Front.Controllers;

public class DashboardController : Controller
{
    private readonly TaskListApiService _taskService;
    private readonly FamilyMemberApiService _familyMemberService;
    private readonly TaskAssignmentApiService _taskAssignmentService;

    public DashboardController(
        TaskListApiService taskService,
        FamilyMemberApiService familyMemberService,
        TaskAssignmentApiService taskAssignmentService)
    {
        _taskService = taskService;
        _familyMemberService = familyMemberService;
        _taskAssignmentService = taskAssignmentService;
    }

    public async Task<IActionResult> Index()
    {
        var tasks = await _taskService.GetAllAsync();
        var familyMembers = await _familyMemberService.GetAllAsync();
        var assignments = await _taskAssignmentService.GetAllAsync();


        var viewModel = new DashboardViewModel
        {
            TotalTasks = tasks.Count,

            CompletedTasks = tasks.Count(
                task => task.Status == TaskState.Completed),

            PendingTasks = tasks.Count(
                task => task.Status == TaskState.Pending),

            TotalFamilyMembers = familyMembers.Count,

            TasksByStatus = Enum.GetValues<TaskState>()
                .ToDictionary(
                    status => status.ToString(),
                    status => tasks.Count(task => task.Status == status)),

            TasksByFamilyMember = assignments
                .Join(
                    familyMembers,
                    assignment => assignment.FamilyMemberId,
                    member => member.Id,
                    (assignment, member) => member.Name)
                .GroupBy(name => name)
                .OrderByDescending(group => group.Count())
                .ToDictionary(
                    group => group.Key,
                    group => group.Count())
        };

        return View(viewModel);

    }
}
