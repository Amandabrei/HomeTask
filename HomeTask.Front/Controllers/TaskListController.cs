using HomeTask.Front.Models.Tasks;
using HomeTask.Front.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeTask.Front.Controllers;

public class TaskListController : Controller
{
    private readonly TaskListApiService _taskListApiService;

    public TaskListController(TaskListApiService taskListApiService)
    {
        _taskListApiService = taskListApiService;
    }

    public async Task<IActionResult> Index(
        int page = 1,
        int pageSize = 10,
        string sortBy = "NameTask",
        string sortDirection = "asc",
        string? filter = null)
    {
        var tasks = await _taskListApiService.GetPagedAsync(
            page,
            pageSize,
            sortBy,
            sortDirection,
            filter);

        ViewData["Filter"] = filter ?? string.Empty;
        ViewData["SortBy"] = sortBy;
        ViewData["SortDirection"] = sortDirection;
        ViewData["PageSize"] = pageSize;

        return View(tasks);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost("/TaskList/Create", Name = "TaskListMvcCreate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskListCreateModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _taskListApiService.CreateAsync(model);

        TempData["Success"] = "Tarefa cadastrada com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var task = await _taskListApiService.GetByIdAsync(id);

        if (task == null)
        {
            return NotFound();
        }

        return View(task);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var task = await _taskListApiService.GetByIdAsync(id);

        if (task == null)
        {
            return NotFound();
        }

        var model = new TaskListUpdateModel
        {
            NameTask = task.NameTask,
            Description = task.Description
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, TaskListUpdateModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _taskListApiService.UpdateAsync(id, model);

        TempData["Success"] = "Tarefa atualizada com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(
    Guid id,
    bool isActive,
    int page = 1,
    int pageSize = 10,
    string sortBy = "NameTask",
    string sortDirection = "asc",
    string? filter = null)
    {
        var updated = await _taskListApiService.SetActiveAsync(id, isActive);

        if (!updated)
        {
            TempData["Error"] = "Tarefa não encontrada.";
        }
        else
        {
            TempData["Success"] = isActive
                ? "Tarefa ativada com sucesso!"
                : "Tarefa desativada com sucesso!";
        }

        return RedirectToAction(nameof(Index), new
        {
            page,
            pageSize,
            sortBy,
            sortDirection,
            filter
        });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        var task = await _taskListApiService.GetByIdAsync(id);

        if (task == null)
        {
            return NotFound();
        }

        return View(task);
    }

    [HttpPost("/TaskList/Delete", Name = "TaskListMvcDelete"), ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var deleted = await _taskListApiService.DeleteAsync(id);

        if (!deleted)
        {
            TempData["Error"] = "Não foi possível excluir a tarefa. Remova as atribuições antes de excluí-la.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Tarefa excluída com sucesso!";

        return RedirectToAction(nameof(Index));
    }
}