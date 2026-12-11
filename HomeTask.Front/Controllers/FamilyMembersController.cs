using HomeTask.Front.Models.FamilyMembers;
using HomeTask.Front.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeTask.Front.Controllers;

public class FamilyMembersController : Controller
{
    private readonly FamilyMemberApiService _familyMemberApiService;

    public FamilyMembersController(
        FamilyMemberApiService familyMemberApiService)
    {
        _familyMemberApiService = familyMemberApiService;
    }

    public async Task<IActionResult> Index(
    int page = 1,
    int pageSize = 10,
    string sortBy = "Name",
    string sortDirection = "asc",
    string? filter = null)
    {
        var familyMembers = await _familyMemberApiService.GetPagedAsync(
            page,
            pageSize,
            sortBy,
            sortDirection,
            filter);

        ViewData["Filter"] = filter ?? string.Empty;
        ViewData["SortBy"] = sortBy;
        ViewData["SortDirection"] = sortDirection;
        ViewData["PageSize"] = pageSize;

        return View(familyMembers);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new FamilyMemberCreateModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FamilyMemberCreateModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _familyMemberApiService.CreateAsync(model);

            TempData["Success"] = "Familiar cadastrado com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Não foi possível cadastrar o familiar. Verifique os dados e tente novamente.");

            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var familyMember = await _familyMemberApiService.GetByIdAsync(id);

        if (familyMember == null)
        {
            return NotFound();
        }

        var model = new FamilyMemberUpdateModel
        {
            Name = familyMember.Name,
            Email = familyMember.Email,
            Whatsapp = familyMember.Whatsapp
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var familyMember = await _familyMemberApiService.GetByIdAsync(id);

        if (familyMember == null)
        {
            return NotFound();
        }

        return View(familyMember);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        Guid id,
        FamilyMemberUpdateModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _familyMemberApiService.UpdateAsync(id, model);

            TempData["Success"] = "Familiar atualizado com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Não foi possível atualizar o familiar. Verifique os dados e tente novamente.");

            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        var familyMember = await _familyMemberApiService.GetByIdAsync(id);

        if (familyMember == null)
        {
            return NotFound();
        }

        return View(familyMember);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        try
        {
            await _familyMemberApiService.DeleteAsync(id);

            TempData["Success"] = "Familiar excluído com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Não foi possível excluir o familiar.";

            return RedirectToAction(nameof(Index));
        }
    }
}
