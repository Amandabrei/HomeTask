using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Services;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Api.DTOs.Responses;
using Microsoft.AspNetCore.Mvc;
using static HomeTask.HomeTask.Core.Services.FamilyMemberService;
using HomeTask.Core.Models.Responses;

namespace HomeTask.HomeTask.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FamilyMemberController : ControllerBase
    {
        private readonly FamilyMemberService _familyMemberService;
        private readonly ILogger<FamilyMemberController> _logger;

        public FamilyMemberController(
            FamilyMemberService familyMemberService,
            ILogger<FamilyMemberController> logger)
        {
            _familyMemberService = familyMemberService;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<FamilyMemberResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var members = await _familyMemberService.GetAllAsync();

            return Ok(members.Select(MapToResponse));
        }

        [HttpGet("paged")]
        [ProducesResponseType(typeof(PagedResponse<FamilyMemberResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPaged(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sortBy = "Name",
            [FromQuery] string sortDirection = "asc",
            [FromQuery] string? filter = null)
        {
            _logger.LogInformation(
                "Recebida solicitação de consulta paginada de membros. Page: {Page}, PageSize: {PageSize}, SortBy: {SortBy}, SortDirection: {SortDirection}, Filter: {Filter}",
                page,
                pageSize,
                sortBy,
                sortDirection,
                filter);

            try
            {
                var result = await _familyMemberService.GetPagedAsync(
                    page,
                    pageSize,
                    sortBy,
                    sortDirection,
                    filter);

                var response = new PagedResponse<FamilyMemberResponse>
                {
                    Page = result.Page,
                    PageSize = result.PageSize,
                    TotalRecords = result.TotalRecords,
                    TotalPages = result.TotalPages,
                    Data = result.Data.Select(MapToResponse).ToList()
                };

                _logger.LogInformation(
                    "Consulta paginada de membros concluída. Page: {Page}, TotalRecords: {TotalRecords}, TotalPages: {TotalPages}",
                    response.Page,
                    response.TotalRecords,
                    response.TotalPages);

                return Ok(response);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Parâmetros inválidos na consulta paginada de membros.");

                return BadRequest(CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Parâmetros inválidos",
                    exception.Message));
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao consultar membros com paginação.");

                throw;
            }
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(FamilyMemberResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var member = await _familyMemberService.GetByIdAsync(id);

            if (member == null)
            {
                return NotFound();
            }

            return Ok(MapToResponse(member));
        }

        [HttpPost]
        [ProducesResponseType(typeof(FamilyMemberResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(
            [FromBody] FamilyMemberCreateRequest request)
        {
            try
            {
                var newFamilyMember = new FamilyMember(
                    request.Name,
                    request.Email,
                    request.Whatsapp
                );

                await _familyMemberService.AddAsync(newFamilyMember);

                var response = MapToResponse(newFamilyMember);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = response.Id },
                    response);
            }
            catch (DuplicateNameException exception)
            {
                return Conflict(CreateProblemDetails(
                    StatusCodes.Status409Conflict,
                    "Nome já cadastrado",
                    exception.Message));
            }
            catch (DuplicateEmailException exception)
            {
                return Conflict(CreateProblemDetails(
                    StatusCodes.Status409Conflict,
                    "E-mail já cadastrado",
                    exception.Message));
            }
            catch (DuplicateWhatsappException exception)
            {
                return Conflict(CreateProblemDetails(
                    StatusCodes.Status409Conflict,
                    "WhatsApp já cadastrado",
                    exception.Message));
            }
            catch (ArgumentException exception)
            {
                return BadRequest(CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Dados inválidos",
                    exception.Message));
            }
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(FamilyMemberResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] FamilyMemberUpdateRequest request)
        {
            try
            {
                var existingMember =
                    await _familyMemberService.GetByIdAsync(id);

                if (existingMember == null)
                {
                    return NotFound();
                }

                existingMember.Name = request.Name;
                existingMember.Email = request.Email;
                existingMember.Whatsapp = request.Whatsapp;

                await _familyMemberService.UpdateAsync(existingMember);

                return Ok(MapToResponse(existingMember));
            }
            catch (DuplicateNameException exception)
            {
                return Conflict(CreateProblemDetails(
                    StatusCodes.Status409Conflict,
                    "Nome já cadastrado",
                    exception.Message));
            }
            catch (DuplicateEmailException exception)
            {
                return Conflict(CreateProblemDetails(
                    StatusCodes.Status409Conflict,
                    "E-mail já cadastrado",
                    exception.Message));
            }
            catch (DuplicateWhatsappException exception)
            {
                return Conflict(CreateProblemDetails(
                    StatusCodes.Status409Conflict,
                    "WhatsApp já cadastrado",
                    exception.Message));
            }
            catch (ArgumentException exception)
            {
                return BadRequest(CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Dados inválidos",
                    exception.Message));
            }
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var member = await _familyMemberService.GetByIdAsync(id);

            if (member == null)
            {
                return NotFound();
            }

            await _familyMemberService.DeleteAsync(id);

            return NoContent();
        }

        private static FamilyMemberResponse MapToResponse(
            FamilyMember member)
        {
            return new FamilyMemberResponse
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Whatsapp = member.Whatsapp,
                CreatedAt = member.CreatedAt,
                IsActive = member.IsActive
            };
        }

        private static ProblemDetails CreateProblemDetails(
            int statusCode,
            string title,
            string detail)
        {
            return new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            };
        }
    }
}
