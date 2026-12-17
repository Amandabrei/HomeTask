using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Api.DTOs.Responses;
using HomeTask.HomeTask.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeTask.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskAssignmentController : ControllerBase
    {
        private readonly TaskAssignmentService _assignmentService;
        private readonly ILogger<TaskAssignmentController> _logger;

        public TaskAssignmentController(
            TaskAssignmentService assignmentService,
            ILogger<TaskAssignmentController> logger)
        {
            _assignmentService = assignmentService;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TaskAssignmentResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var assignments = await _assignmentService.GetAllAsync();

            return Ok(assignments.Select(MapToResponse));
        }

        [HttpGet("paged")]
        [ProducesResponseType(typeof(PagedResponse<TaskAssignmentPagedItem>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPaged(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sortBy = "TaskName",
            [FromQuery] string sortDirection = "asc",
            [FromQuery] string? filter = null)
        {
            _logger.LogInformation(
                "Recebida solicitação de consulta paginada de atribuições. Page: {Page}, PageSize: {PageSize}, SortBy: {SortBy}, SortDirection: {SortDirection}, Filter: {Filter}",
                page,
                pageSize,
                sortBy,
                sortDirection,
                filter);

            try
            {
                var result = await _assignmentService.GetPagedAsync(
                    page,
                    pageSize,
                    sortBy,
                    sortDirection,
                    filter);

                var response = new PagedResponse<TaskAssignmentPagedItem>
                {
                    Page = result.Page,
                    PageSize = result.PageSize,
                    TotalRecords = result.TotalRecords,
                    TotalPages = result.TotalPages,
                    Data = result.Data.ToList()
                };

                _logger.LogInformation(
                    "Consulta paginada de atribuições concluída. Page: {Page}, TotalRecords: {TotalRecords}, TotalPages: {TotalPages}",
                    response.Page,
                    response.TotalRecords,
                    response.TotalPages);

                return Ok(response);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Parâmetros inválidos na consulta paginada de atribuições.");

                return BadRequest(CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Parâmetros inválidos",
                    exception.Message));
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao consultar atribuições com paginação.");

                throw;
            }
        }

        [HttpGet("export")]
        [ProducesResponseType(typeof(IEnumerable<TaskAssignmentPagedItem>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllForExport(
    [FromQuery] string sortBy = "TaskName",
    [FromQuery] string sortDirection = "asc",
    [FromQuery] string? filter = null)
        {
            _logger.LogInformation(
                "Requisição recebida para exportação de atribuições. Ordenação: {SortBy}, Direção: {SortDirection}",
                sortBy,
                sortDirection);

            try
            {
                var assignments = await _assignmentService.GetAllForExportAsync(
                    sortBy,
                    sortDirection,
                    filter);

                _logger.LogInformation(
                    "Exportação de atribuições consultada com sucesso. Total de registros: {Total}",
                    assignments.Count());

                return Ok(assignments);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Parâmetros inválidos na consulta de exportação de atribuições.");

                return BadRequest(CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Parâmetros inválidos",
                    exception.Message));
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar atribuições para exportação.");

                throw;
            }
        }

        [HttpGet("{id:guid}")]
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

        [HttpGet("task/{taskId:guid}")]
        [ProducesResponseType(typeof(IEnumerable<TaskAssignmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByTaskId(Guid taskId)
        {
            try
            {
                var assignments =
                    await _assignmentService.GetByTaskIdAsync(taskId);

                return Ok(assignments.Select(MapToResponse));
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Tarefa não encontrada",
                    exception.Message));
            }
        }

        [HttpGet("member/{familyMemberId:guid}")]
        [ProducesResponseType(typeof(IEnumerable<TaskAssignmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByFamilyMemberId(Guid familyMemberId)
        {
            try
            {
                var assignments =
                    await _assignmentService.GetByFamilyMemberIdAsync(familyMemberId);

                return Ok(assignments.Select(MapToResponse));
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Integrante não encontrado",
                    exception.Message));
            }
        }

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
                    request.FamilyMemberId);

                await _assignmentService.AddAsync(newAssignment);

                var response = MapToResponse(newAssignment);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newAssignment.Id },
                    response);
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

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            Guid id,
            TaskAssignmentUpdateRequest request)
        {
            var existingAssignment =
                await _assignmentService.GetByIdAsync(id);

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

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existingAssignment =
                await _assignmentService.GetByIdAsync(id);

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

        private static TaskAssignmentResponse MapToResponse(
            TaskAssignment assignment)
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
