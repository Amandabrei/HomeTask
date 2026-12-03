using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Api.DTOs.Responses;
using HomeTask.HomeTask.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeTask.Api.Controllers
{
    /// <summary>
    /// Gerencia as operações de cadastro e manutenção dos membros da família.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class FamilyMemberController : ControllerBase
    {
        private readonly FamilyMemberService _familyMemberService;

        /// <summary>
        /// Inicializa o controller de membros da família.
        /// </summary>
        public FamilyMemberController(FamilyMemberService familyMemberService)
        {
            _familyMemberService = familyMemberService;
        }

        /// <summary>
        /// Retorna todos os membros da família cadastrados.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<FamilyMemberResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var familyMembers = await _familyMemberService.GetAllAsync();

            var response = familyMembers.Select(MapToResponse);

            return Ok(response);
        }

        /// <summary>
        /// Busca um membro da família pelo identificador.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(FamilyMemberResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var familyMember = await _familyMemberService.GetByIdAsync(id);

            if (familyMember == null)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Membro não encontrado",
                    "Não foi encontrado um membro da família com o identificador informado."));
            }

            return Ok(MapToResponse(familyMember));
        }

        /// <summary>
        /// Cadastra um novo membro da família.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(FamilyMemberResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(FamilyMemberCreateRequest request)
        {
            try
            {
                var newFamilyMember = new FamilyMember(
                    request.Name,
                    request.Email
                );

                await _familyMemberService.AddAsync(newFamilyMember);

                var response = MapToResponse(newFamilyMember);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newFamilyMember.Id },
                    response
                );
            }
            catch (DuplicateEmailException exception)
            {
                return Conflict(CreateProblemDetails(
                    StatusCodes.Status409Conflict,
                    "E-mail já cadastrado",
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

        /// <summary>
        /// Atualiza os dados de um membro da família existente.
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(
            Guid id,
            FamilyMemberUpdateRequest request)
        {
            var existingMember = await _familyMemberService.GetByIdAsync(id);

            if (existingMember == null)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Membro não encontrado",
                    "Não foi encontrado um membro da família com o identificador informado."));
            }

            try
            {
                existingMember.Name = request.Name;
                existingMember.Email = request.Email;

                await _familyMemberService.UpdateAsync(existingMember);

                return NoContent();
            }
            catch (DuplicateEmailException exception)
            {
                return Conflict(CreateProblemDetails(
                    StatusCodes.Status409Conflict,
                    "E-mail já cadastrado",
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

        /// <summary>
        /// Exclui um membro da família pelo identificador.
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existingMember = await _familyMemberService.GetByIdAsync(id);

            if (existingMember == null)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Membro não encontrado",
                    "Não foi encontrado um membro da família com o identificador informado."));
            }

            await _familyMemberService.DeleteAsync(id);

            return NoContent();
        }

        /// <summary>
        /// Converte a entidade em DTO de resposta.
        /// </summary>
        private static FamilyMemberResponse MapToResponse(FamilyMember member)
        {
            return new FamilyMemberResponse
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                CreatedAt = member.CreatedAt,
                IsActive = member.IsActive
            };
        }

        /// <summary>
        /// Cria uma resposta padronizada para erros da API.
        /// </summary>
        private static ProblemDetails CreateProblemDetails(
            int status,
            string title,
            string detail)
        {
            return new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail
            };
        }
    }
}
