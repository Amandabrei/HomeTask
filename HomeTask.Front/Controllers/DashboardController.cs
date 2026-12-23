using HomeTask.Front.Models.Dashboard;
using HomeTask.Front.Services;
using HomeTask.HomeTask.Core.Enums;
using Microsoft.AspNetCore.Mvc;

namespace HomeTask.Front.Controllers;

public class DashboardController : Controller
{
    private readonly FamilyMemberApiService _familyMemberService;
    private readonly TaskAssignmentApiService _taskAssignmentService;

    public DashboardController(
        FamilyMemberApiService familyMemberService,
        TaskAssignmentApiService taskAssignmentService)
    {
        _familyMemberService = familyMemberService;
        _taskAssignmentService = taskAssignmentService;
    }

    public async Task<IActionResult> Index()
    {
        var familyMembers = await _familyMemberService.GetAllAsync();
        var assignments = await _taskAssignmentService.GetAllAsync();

        var viewModel = new DashboardViewModel
        {
            TotalTasks = assignments.Count,

            CompletedTasks = assignments.Count(
        assignment => assignment.Status == TaskState.Completed),

            PendingTasks = assignments.Count(
        assignment => assignment.Status == TaskState.Pending),

            InProgressTasks = assignments.Count(
        assignment => assignment.Status == TaskState.InProgress),

            CanceledTasks = assignments.Count(
        assignment => assignment.Status == TaskState.Canceled),

            TotalFamilyMembers = familyMembers.Count,

            TasksByStatus = Enum.GetValues<TaskState>()
        .ToDictionary(
            status => status.ToString(),
            status => assignments.Count(
                assignment => assignment.Status == status)),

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
