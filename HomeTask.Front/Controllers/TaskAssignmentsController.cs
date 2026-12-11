using HomeTask.Front.Models;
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
            var member = members.FirstOrDefault(
                m => m.Id == assignment.FamilyMemberId);

            var task = tasks.FirstOrDefault(
                t => t.Id == assignment.TaskListId);

            assignment.FamilyMemberName =
                member?.Name ?? "Membro não encontrado";

            assignment.FamilyMemberWhatsapp =
                member?.Whatsapp ?? string.Empty;

            assignment.TaskName =
                task?.NameTask ?? "Tarefa não encontrada";

            assignment.TaskDescription =
                task?.Description;

            assignment.TaskDueDate =
                task?.DueDate;
        }

        return assignments;
    }

    public async Task<IActionResult> Index(
        int page = 1,
        int pageSize = 10,
        string sortBy = "TaskName",
        string sortDirection = "asc",
        string? filter = null)
    {
        var assignments = await _assignmentApiService.GetPagedAsync(
            page,
            pageSize,
            sortBy,
            sortDirection,
            filter);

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
    public async Task<IActionResult> Create(TaskAssignmentCreateModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync(
                model.TaskListId,
                model.FamilyMemberId);

            return View(model);
        }

        await _assignmentApiService.CreateAsync(model);

        TempData["Success"] = "Atribuição cadastrada com sucesso!";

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

        TempData["Success"] = "Atribuição atualizada com sucesso!";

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

        TempData["Success"] = "Atribuição excluída com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ByTask(Guid taskId)
    {
        var assignments = await _assignmentApiService.GetByTaskIdAsync(taskId);

        assignments = await AddNamesAsync(assignments);

        ViewBag.TaskId = taskId;

        return View("Index", CreatePagedResponse(assignments));
    }

    [HttpGet]
    public async Task<IActionResult> ByMember(Guid familyMemberId)
    {
        var assignments =
            await _assignmentApiService.GetByFamilyMemberIdAsync(familyMemberId);

        assignments = await AddNamesAsync(assignments);

        ViewBag.FamilyMemberId = familyMemberId;

        return View("Index", CreatePagedResponse(assignments));
    }

    private static PagedResponseModel<TaskAssignmentResponseModel>
        CreatePagedResponse(List<TaskAssignmentResponseModel> assignments)
    {
        return new PagedResponseModel<TaskAssignmentResponseModel>
        {
            Page = 1,
            PageSize = Math.Max(assignments.Count, 1),
            TotalRecords = assignments.Count,
            TotalPages = assignments.Count > 0 ? 1 : 0,
            Data = assignments
        };
    }
}
