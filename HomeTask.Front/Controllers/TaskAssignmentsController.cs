using HomeTask.Front.Models;
using HomeTask.Front.Models.TaskAssignments;
using HomeTask.Front.Services;
using HomeTask.HomeTask.Core.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text;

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

        var availableTasks = tasks
            .Where(t => t.IsActive || t.Id == selectedTaskId)
            .ToList();

        ViewBag.Tasks = new SelectList(
            availableTasks,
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

            assignment.TaskDescription = task?.Description;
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
    public async Task<IActionResult> Export(
        string sortBy = "TaskName",
        string sortDirection = "asc",
        string? filter = null)
    {
        var assignments = await _assignmentApiService.GetAllForExportAsync(
            sortBy,
            sortDirection,
            filter);

        assignments = await AddNamesAsync(assignments);

        var csv = BuildCsv(assignments);

        var fileName =
            $"HomeTask_Relatorio_Atribuicoes_{DateTime.Now:yyyy-MM-dd}.csv";

        var bytes = Encoding.UTF8.GetPreamble()
            .Concat(Encoding.UTF8.GetBytes(csv))
            .ToArray();

        return File(bytes, "text/csv; charset=utf-8", fileName);
    }

    private static string BuildCsv(
        List<TaskAssignmentResponseModel> assignments)
    {
        var builder = new StringBuilder();

        builder.AppendLine(
            "ID;Tarefa;Descrição;Membro;ID da Lista;Data de Atribuição;Data de Conclusão;Status;Data Limite");

        foreach (var item in assignments)
        {
            var status = item.Status switch
            {
                TaskState.Pending => "Pendente",
                TaskState.InProgress => "Em andamento",
                TaskState.Completed => "Concluída",
                TaskState.Canceled => "Cancelada",
                _ => "Desconhecido"
            };

            var values = new[]
            {
                item.Id.ToString(),
                item.TaskName,
                item.TaskDescription,
                item.FamilyMemberName,
                item.TaskListId.ToString(),
                FormatDate(item.AssignedAt),
                FormatNullableDate(item.CompletedAt),
                status,
                FormatDateOnly(item.DueDate)
            };

            builder.AppendLine(string.Join(";",
                values.Select(EscapeCsvField)));
        }

        return builder.ToString();
    }

    private static string FormatDateOnly(DateOnly date)
    {
        return date.ToString("dd/MM/yyyy");
    }

    private static string FormatDate(DateTime date)
    {
        var brasiliaTimeZone = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows()
                ? "E. South America Standard Time"
                : "America/Sao_Paulo");

        var utcDate = DateTime.SpecifyKind(date, DateTimeKind.Utc);

        var brasiliaDate = TimeZoneInfo.ConvertTimeFromUtc(
            utcDate,
            brasiliaTimeZone);

        return brasiliaDate.ToString("dd/MM/yyyy HH:mm");
    }

    private static string FormatNullableDate(DateTime? date)
    {
        return date.HasValue
            ? FormatDate(date.Value)
            : string.Empty;
    }

    private static string EscapeCsvField(string? value)
    {
        value ??= string.Empty;

        if (value.StartsWith('=') ||
            value.StartsWith('+') ||
            value.StartsWith('-') ||
            value.StartsWith('@') ||
            value.StartsWith('\t') ||
            value.StartsWith('\r'))
        {
            value = "'" + value;
        }

        return "\"" + value.Replace("\"", "\"\"") + "\"";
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

        TempData["Success"] =
            "Atribuição cadastrada com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var assignment = await _assignmentApiService.GetByIdAsync(id);

        if (assignment == null)
            return NotFound();

        var assignments = await AddNamesAsync([assignment]);

        return View(assignments.First());
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var assignment = await _assignmentApiService.GetByIdAsync(id);

        if (assignment == null)
            return NotFound();

        var model = new TaskAssignmentUpdateModel
        {
            TaskListId = assignment.TaskListId,
            FamilyMemberId = assignment.FamilyMemberId,
            DueDate = assignment.DueDate,
            Status = assignment.Status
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

        TempData["Success"] =
            "Atribuição atualizada com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        var assignment = await _assignmentApiService.GetByIdAsync(id);

        if (assignment == null)
            return NotFound();

        var assignments = await AddNamesAsync([assignment]);

        return View(assignments.First());
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _assignmentApiService.DeleteAsync(id);

        TempData["Success"] =
            "Atribuição excluída com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ByTask(Guid taskId)
    {
        var assignments =
            await _assignmentApiService.GetByTaskIdAsync(taskId);

        assignments = await AddNamesAsync(assignments);

        ViewBag.TaskId = taskId;

        return View("Index", CreatePagedResponse(assignments));
    }

    [HttpGet]
    public async Task<IActionResult> ByMember(Guid familyMemberId)
    {
        var assignments =
            await _assignmentApiService.GetByFamilyMemberIdAsync(
                familyMemberId);

        assignments = await AddNamesAsync(assignments);

        ViewBag.FamilyMemberId = familyMemberId;

        return View("Index", CreatePagedResponse(assignments));
    }

    private static PagedResponseModel<TaskAssignmentResponseModel>
        CreatePagedResponse(
            List<TaskAssignmentResponseModel> assignments)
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
