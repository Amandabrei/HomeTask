using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Api.DTOs.Responses;
using HomeTask.HomeTask.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeTask.Api.Controllers
{
    /// <summary>
    /// Gerencia as atribuições de tarefas aos membros da família.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TaskAssignmentController : ControllerBase
    {
        private readonly TaskAssignmentService _assignmentService;

        /// <summary>
        /// Inicializa o controller de atribuições.
        /// </summary>
        public TaskAssignmentController(TaskAssignmentService assignmentService)
        {
            _assignmentService = assignmentService;
        }

        /// <summary>
        /// Retorna todas as atribuições cadastradas.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TaskAssignmentResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var assignments = await _assignmentService.GetAllAsync();

            var response = assignments.Select(MapToResponse);

            return Ok(response);
        }

        /// <summary>
        /// Busca uma atribuição pelo identificador.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TaskAssignmentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var assignment = await _assignmentService.GetByIdAsync(id);

            if (assignment == null)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Atribuição não encontrada",
                    "Não foi encontrada uma atribuição com o identificador informado."));
            }

            return Ok(MapToResponse(assignment));
        }

        /// <summary>
        /// Retorna as atribuições vinculadas a uma tarefa.
        /// </summary>

        [HttpGet("task/{taskId}")]
        [ProducesResponseType(typeof(IEnumerable<TaskAssignmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByTaskId(Guid taskId)
        {
            try
            {
                var assignments = await _assignmentService.GetByTaskIdAsync(taskId);

                var response = assignments.Select(MapToResponse);

                return Ok(response);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Tarefa não encontrada",
                    exception.Message));
            }
        }


        /// <summary>
        /// Retorna as atribuições vinculadas a um membro da família.
        /// </summary>

        [HttpGet("member/{familyMemberId}")]
        [ProducesResponseType(typeof(IEnumerable<TaskAssignmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByFamilyMemberId(Guid familyMemberId)
        {
            try
            {
                var assignments = await _assignmentService.GetByFamilyMemberIdAsync(familyMemberId);

                var response = assignments.Select(MapToResponse);

                return Ok(response);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Integrante não encontrado",
                    exception.Message));
            }
        }


        /// <summary>
        /// Cria uma atribuição de tarefa para um membro da família.
        /// </summary>

        [HttpPost]
        [ProducesResponseType(typeof(TaskAssignmentResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Create(TaskAssignmentCreateRequest request)
        {
            try
            {
                var newAssignment = new TaskAssignment(
                    request.TaskListId,
                    request.FamilyMemberId
                );

                await _assignmentService.AddAsync(newAssignment);

                var response = MapToResponse(newAssignment);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newAssignment.Id },
                    response
                );
            }
            catch (ArgumentException exception)
            {
                return BadRequest(CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Dados inválidos",
                    exception.Message));
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Referência não encontrada",
                    exception.Message));
            }
        }

        /// <summary>
        /// Atualiza uma atribuição existente.
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            Guid id,
            TaskAssignmentUpdateRequest request)
        {
            var existingAssignment = await _assignmentService.GetByIdAsync(id);

            if (existingAssignment == null)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Atribuição não encontrada",
                    "Não foi encontrada uma atribuição com o identificador informado."));
            }

            try
            {
                existingAssignment.TaskListId = request.TaskListId;
                existingAssignment.FamilyMemberId = request.FamilyMemberId;
                existingAssignment.CompletedAt = request.CompletedAt;

                await _assignmentService.UpdateAsync(existingAssignment);

                return NoContent();
            }
            catch (ArgumentException exception)
            {
                return BadRequest(CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Dados inválidos",
                    exception.Message));
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Referência não encontrada",
                    exception.Message));
            }
        }

        /// <summary>
        /// Remove uma atribuição pelo identificador.
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existingAssignment = await _assignmentService.GetByIdAsync(id);

            if (existingAssignment == null)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Atribuição não encontrada",
                    "Não foi encontrada uma atribuição com o identificador informado."));
            }

            await _assignmentService.DeleteAsync(id);

            return NoContent();
        }

        /// <summary>
        /// Converte a entidade em DTO de resposta.
        /// </summary>
        private static TaskAssignmentResponse MapToResponse(TaskAssignment assignment)
        {
            return new TaskAssignmentResponse
            {
                Id = assignment.Id,
                TaskListId = assignment.TaskListId,
                FamilyMemberId = assignment.FamilyMemberId,
                AssignedAt = assignment.AssignedAt,
                CompletedAt = assignment.CompletedAt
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
