using HomeTask.Front.Models.TaskAssignments;
using HomeTask.Front.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HomeTask.Front.Controllers;

public class TaskAssignmentsController : Controller
{
    private readonly TaskAssignmentApiService _assignmentApiService;
    private readonly FamilyMemberApiService _familyMemberApiService;
    private readonly TaskListApiService _taskListApiService;

    public TaskAssignmentsController(
        TaskAssignmentApiService assignmentApiService,
        FamilyMemberApiService familyMemberApiService,
        TaskListApiService taskListApiService)
    {
        _assignmentApiService = assignmentApiService;
        _familyMemberApiService = familyMemberApiService;
        _taskListApiService = taskListApiService;
    }

    private async Task LoadSelectListsAsync(
    Guid? selectedTaskId = null,
    Guid? selectedMemberId = null)
    {
        var tasks = await _taskListApiService.GetAllAsync();
        var members = await _familyMemberApiService.GetAllAsync();

        ViewBag.Tasks = new SelectList(
            tasks,
            "Id",
            "NameTask",
            selectedTaskId);

        ViewBag.FamilyMembers = new SelectList(
            members,
            "Id",
            "Name",
            selectedMemberId);
    }

    private async Task<List<TaskAssignmentResponseModel>> AddNamesAsync(
    List<TaskAssignmentResponseModel> assignments)
    {
        var members = await _familyMemberApiService.GetAllAsync();
        var tasks = await _taskListApiService.GetAllAsync();

        foreach (var assignment in assignments)
        {
            assignment.FamilyMemberName =
                members.FirstOrDefault(m => m.Id == assignment.FamilyMemberId)?.Name
                ?? "Membro não encontrado";

            assignment.TaskName =
                tasks.FirstOrDefault(t => t.Id == assignment.TaskListId)?.NameTask
                ?? "Tarefa não encontrada";
        }

        return assignments;
    }

    public async Task<IActionResult> Index()
    {
        var assignments = await _assignmentApiService.GetAllAsync();
        assignments = await AddNamesAsync(assignments);

        return View(assignments);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadSelectListsAsync();

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        TaskAssignmentCreateModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync(
                model.TaskListId,
                model.FamilyMemberId);

            return View(model);
        }

        await _assignmentApiService.CreateAsync(model);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var assignment = await _assignmentApiService.GetByIdAsync(id);

        if (assignment == null)
        {
            return NotFound();
        }

        var assignments = await AddNamesAsync([assignment]);

        return View(assignments.First());
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var assignment = await _assignmentApiService.GetByIdAsync(id);

        if (assignment == null)
        {
            return NotFound();
        }

        var model = new TaskAssignmentUpdateModel
        {
            TaskListId = assignment.TaskListId,
            FamilyMemberId = assignment.FamilyMemberId,
            CompletedAt = assignment.CompletedAt
        };

        await LoadSelectListsAsync(
            model.TaskListId,
            model.FamilyMemberId);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        Guid id,
        TaskAssignmentUpdateModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync(
                model.TaskListId,
                model.FamilyMemberId);

            return View(model);
        }

        await _assignmentApiService.UpdateAsync(id, model);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        var assignment = await _assignmentApiService.GetByIdAsync(id);

        if (assignment == null)
        {
            return NotFound();
        }

        var assignments = await AddNamesAsync([assignment]);

        return View(assignments.First());
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _assignmentApiService.DeleteAsync(id);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ByTask(Guid taskId)
    {
        var assignments = await _assignmentApiService.GetByTaskIdAsync(taskId);

        assignments = await AddNamesAsync(assignments);

        ViewBag.TaskId = taskId;

        return View("Index", assignments);
    }

    [HttpGet]
    public async Task<IActionResult> ByMember(Guid familyMemberId)
    {
        var assignments =
            await _assignmentApiService.GetByFamilyMemberIdAsync(familyMemberId);

        assignments = await AddNamesAsync(assignments);

        ViewBag.FamilyMemberId = familyMemberId;

        return View("Index", assignments);
    }
}
