using HomeTask.Front.Models.FamilyMembers;
using HomeTask.Front.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeTask.Front.Controllers;

public class FamilyMembersController : Controller
{
    private readonly FamilyMemberApiService _familyMemberApiService;
    private readonly ILogger<FamilyMembersController> _logger;

    public FamilyMembersController(
        FamilyMemberApiService familyMemberApiService,
        ILogger<FamilyMembersController> logger)
    {
        _familyMemberApiService = familyMemberApiService;
        _logger = logger;
    }

    public async Task<IActionResult> Index(
        int page = 1,
        int pageSize = 10,
        string sortBy = "Name",
        string sortDirection = "asc",
        string? filter = null)
    {
        _logger.LogInformation(
            "Iniciando consulta de familiares. Página: {Page}, Tamanho: {PageSize}, Filtro: {Filter}",
            page, pageSize, filter);

        try
        {
            _logger.LogInformation(
                "Consultando familiares na API.");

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

            _logger.LogInformation(
                "Consulta de familiares finalizada com sucesso.");

            return View(familyMembers);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Erro ao consultar familiares.");

            throw;
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        _logger.LogInformation(
            "Iniciando exibição da tela de cadastro de familiar.");

        try
        {
            var model = new FamilyMemberCreateModel();

            _logger.LogInformation(
                "Tela de cadastro de familiar carregada com sucesso.");

            return View(model);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Erro ao carregar tela de cadastro de familiar.");

            throw;
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FamilyMemberCreateModel model)
    {
        _logger.LogInformation(
            "Iniciando cadastro de familiar. Nome: {Name}",
            model.Name);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning(
                "Cadastro de familiar interrompido por erros de validação.");

            return View(model);
        }

        try
        {
            _logger.LogInformation(
                "Enviando dados do familiar para a API.");

            await _familyMemberApiService.CreateAsync(model);

            TempData["Success"] = "Familiar cadastrado com sucesso!";

            _logger.LogInformation(
                "Cadastro de familiar finalizado com sucesso. Nome: {Name}",
                model.Name);

            return RedirectToAction(nameof(Index));
        }
        catch (ApiProblemException exception)
        {
            _logger.LogWarning(
                exception,
                "API recusou o cadastro do familiar. Nome: {Name}",
                model.Name);

            ModelState.AddModelError(string.Empty, exception.Message);

            return View(model);
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(
                exception,
                "Erro de comunicação ao cadastrar familiar. Nome: {Name}",
                model.Name);

            ModelState.AddModelError(
                string.Empty,
                "Não foi possível cadastrar o familiar. Verifique os dados e tente novamente.");

            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        _logger.LogInformation(
            "Iniciando consulta de familiar para edição. ID: {Id}",
            id);

        try
        {
            _logger.LogInformation(
                "Buscando familiar na API para edição. ID: {Id}",
                id);

            var familyMember = await _familyMemberApiService.GetByIdAsync(id);

            if (familyMember == null)
            {
                _logger.LogWarning(
                    "Familiar não encontrado para edição. ID: {Id}",
                    id);

                return NotFound();
            }

            var model = new FamilyMemberUpdateModel
            {
                Name = familyMember.Name,
                Email = familyMember.Email,
                Whatsapp = familyMember.Whatsapp
            };

            _logger.LogInformation(
                "Dados do familiar carregados para edição. ID: {Id}",
                id);

            return View(model);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Erro ao carregar familiar para edição. ID: {Id}",
                id);

            throw;
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        _logger.LogInformation(
            "Iniciando consulta de detalhes do familiar. ID: {Id}",
            id);

        try
        {
            _logger.LogInformation(
                "Buscando detalhes do familiar na API. ID: {Id}",
                id);

            var familyMember = await _familyMemberApiService.GetByIdAsync(id);

            if (familyMember == null)
            {
                _logger.LogWarning(
                    "Familiar não encontrado para consulta de detalhes. ID: {Id}",
                    id);

                return NotFound();
            }

            _logger.LogInformation(
                "Consulta de detalhes do familiar finalizada com sucesso. ID: {Id}",
                id);

            return View(familyMember);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Erro ao consultar detalhes do familiar. ID: {Id}",
                id);

            throw;
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        Guid id,
        FamilyMemberUpdateModel model)
    {
        _logger.LogInformation(
            "Iniciando atualização de familiar. ID: {Id}, Nome: {Name}",
            id, model.Name);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning(
                "Atualização de familiar interrompida por erros de validação. ID: {Id}",
                id);

            return View(model);
        }

        try
        {
            _logger.LogInformation(
                "Enviando atualização do familiar para a API. ID: {Id}",
                id);

            await _familyMemberApiService.UpdateAsync(id, model);

            TempData["Success"] = "Familiar atualizado com sucesso!";

            _logger.LogInformation(
                "Atualização de familiar finalizada com sucesso. ID: {Id}",
                id);

            return RedirectToAction(nameof(Index));
        }
        catch (ApiProblemException exception)
        {
            _logger.LogWarning(
                exception,
                "API recusou a atualização do familiar. ID: {Id}",
                id);

            ModelState.AddModelError(string.Empty, exception.Message);

            return View(model);
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(
                exception,
                "Erro de comunicação ao atualizar familiar. ID: {Id}",
                id);

            ModelState.AddModelError(
                string.Empty,
                "Não foi possível atualizar o familiar. Verifique os dados e tente novamente.");

            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation(
            "Iniciando consulta de familiar para exclusão. ID: {Id}",
            id);

        try
        {
            _logger.LogInformation(
                "Buscando familiar na API para exclusão. ID: {Id}",
                id);

            var familyMember = await _familyMemberApiService.GetByIdAsync(id);

            if (familyMember == null)
            {
                _logger.LogWarning(
                    "Familiar não encontrado para exclusão. ID: {Id}",
                    id);

                return NotFound();
            }

            _logger.LogInformation(
                "Familiar carregado para confirmação de exclusão. ID: {Id}",
                id);

            return View(familyMember);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Erro ao carregar familiar para exclusão. ID: {Id}",
                id);

            throw;
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        _logger.LogInformation(
            "Iniciando exclusão de familiar. ID: {Id}",
            id);

        try
        {
            _logger.LogInformation(
                "Enviando solicitação de exclusão para a API. ID: {Id}",
                id);

            await _familyMemberApiService.DeleteAsync(id);

            TempData["Success"] = "Familiar excluído com sucesso!";

            _logger.LogInformation(
                "Exclusão de familiar finalizada com sucesso. ID: {Id}",
                id);

            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(
                exception,
                "Erro ao excluir familiar. ID: {Id}",
                id);

            TempData["Error"] = "Não foi possível excluir o familiar.";

            return RedirectToAction(nameof(Index));
        }
    }
}
