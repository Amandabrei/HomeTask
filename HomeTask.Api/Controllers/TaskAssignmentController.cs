using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;
using HomeTask.Core.Services;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Api.DTOs.Responses;
using HomeTask.HomeTask.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeTask.Api.Controllers
{
    /// <summary>
    /// Gerencia as atribuições de atividades aos integrantes da família.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TaskAssignmentController : ControllerBase
    {
        private readonly TaskAssignmentService _assignmentService;
        private readonly ILogger<TaskAssignmentController> _logger;

        /// <summary>
        /// Inicializa o controller de atribuições.
        /// </summary>
        public TaskAssignmentController(
            TaskAssignmentService assignmentService,
            ILogger<TaskAssignmentController> logger)
        {
            _assignmentService = assignmentService;
            _logger = logger;
        }

        /// <summary>
        /// Retorna todas as atribuições cadastradas.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TaskAssignmentResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var assignments = await _assignmentService.GetAllAsync();

            return Ok(assignments.Select(MapToResponse));
        }

        /// <summary>
        /// Retorna as atribuições de forma paginada, permitindo filtros e ordenação.
        /// </summary>
        [HttpGet("paged")]
        [ProducesResponseType(typeof(PagedResponse<TaskAssignmentPagedItem>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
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
                    filter,
                    sortBy,
                    sortDirection);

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

        /// <summary>
        /// Retorna todas as atribuições para exportação, respeitando filtros e ordenação.
        /// </summary>
        [HttpGet("export")]
        [ProducesResponseType(typeof(IEnumerable<TaskAssignmentPagedItem>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllForExport(
            [FromQuery] string sortBy = "TaskName",
            [FromQuery] string sortDirection = "asc",
            [FromQuery] string? filter = null)
        {
            _logger.LogInformation(
                "Requisição recebida para exportação de atribuições. Ordenação: {SortBy}, Direção: {SortDirection}, Filtro: {Filter}",
                sortBy,
                sortDirection,
                filter);

            try
            {
                var assignments = (
                    await _assignmentService.GetAllForExportAsync(
                        filter,
                        sortBy,
                        sortDirection)).ToList();

                _logger.LogInformation(
                    "Exportação de atribuições consultada com sucesso. Total de registros: {Total}",
                    assignments.Count);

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

        /// <summary>
        /// Retorna uma atribuição pelo seu identificador.
        /// </summary>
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

        /// <summary>
        /// Retorna todas as atribuições vinculadas a uma atividade.
        /// </summary>
        [HttpGet("task/{taskId:guid}")]
        [ProducesResponseType(typeof(IEnumerable<TaskAssignmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetByTaskId(Guid taskId)
        {
            try
            {
                var assignments =
                    await _assignmentService.GetByTaskIdAsync(taskId);

                return Ok(assignments.Select(MapToResponse));
            }
            catch (ArgumentException exception)
            {
                return BadRequest(CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Identificador inválido",
                    exception.Message));
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Atividade não encontrada",
                    exception.Message));
            }
        }

        /// <summary>
        /// Retorna todas as atribuições vinculadas a um integrante.
        /// </summary>
        [HttpGet("member/{familyMemberId:guid}")]
        [ProducesResponseType(typeof(IEnumerable<TaskAssignmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetByFamilyMemberId(Guid familyMemberId)
        {
            try
            {
                var assignments =
                    await _assignmentService.GetByFamilyMemberIdAsync(familyMemberId);

                return Ok(assignments.Select(MapToResponse));
            }
            catch (ArgumentException exception)
            {
                return BadRequest(CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Identificador inválido",
                    exception.Message));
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
        /// Cria uma nova atribuição de atividade a um integrante.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(TaskAssignmentResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(TaskAssignmentCreateRequest request)
        {
            _logger.LogInformation(
                "Recebida solicitação para criar atribuição. TaskListId: {TaskListId}, FamilyMemberId: {FamilyMemberId}, DueDate: {DueDate}",
                request.TaskListId,
                request.FamilyMemberId,
                request.DueDate);

            try
            {
                var newAssignment = new TaskAssignment(
                    request.TaskListId,
                    request.FamilyMemberId,
                    request.DueDate);

                await _assignmentService.AddAsync(newAssignment);

                var response = MapToResponse(newAssignment);

                _logger.LogInformation(
                    "Atribuição criada com sucesso. AssignmentId: {AssignmentId}",
                    newAssignment.Id);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newAssignment.Id },
                    response);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Dados inválidos ao criar atribuição.");

                return BadRequest(CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Dados inválidos",
                    exception.Message));
            }
            catch (KeyNotFoundException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Referência não encontrada ao criar atribuição.");

                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Referência não encontrada",
                    exception.Message));
            }
            catch (InvalidOperationException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Não foi possível criar a atribuição devido ao estado da atividade.");

                return Conflict(CreateProblemDetails(
                    StatusCodes.Status409Conflict,
                    "Não foi possível criar a atribuição",
                    exception.Message));
            }
        }

        /// <summary>
        /// Atualiza os dados e o status de uma atribuição existente.
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(
            Guid id,
            TaskAssignmentUpdateRequest request)
        {
            _logger.LogInformation(
                "Recebida solicitação para atualizar atribuição. AssignmentId: {AssignmentId}",
                id);

            try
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

                existingAssignment.TaskListId = request.TaskListId;
                existingAssignment.FamilyMemberId = request.FamilyMemberId;
                existingAssignment.DueDate = request.DueDate;
                existingAssignment.Status = request.Status;

                await _assignmentService.UpdateAsync(existingAssignment);

                _logger.LogInformation(
                    "Atribuição atualizada com sucesso. AssignmentId: {AssignmentId}",
                    id);

                return NoContent();
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Dados inválidos ao atualizar atribuição. AssignmentId: {AssignmentId}",
                    id);

                return BadRequest(CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Dados inválidos",
                    exception.Message));
            }
            catch (KeyNotFoundException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Referência não encontrada ao atualizar atribuição. AssignmentId: {AssignmentId}",
                    id);

                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Referência não encontrada",
                    exception.Message));
            }
            catch (InvalidOperationException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Não foi possível atualizar a atribuição. AssignmentId: {AssignmentId}",
                    id);

                return Conflict(CreateProblemDetails(
                    StatusCodes.Status409Conflict,
                    "Não foi possível atualizar a atribuição",
                    exception.Message));
            }
        }

        /// <summary>
        /// Exclui uma atribuição pelo seu identificador.
        /// </summary>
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

            _logger.LogInformation(
                "Atribuição excluída com sucesso. AssignmentId: {AssignmentId}",
                id);

            return NoContent();
        }

        /// <summary>
        /// Converte uma entidade de atribuição para o modelo de resposta da API.
        /// </summary>
        private static TaskAssignmentResponse MapToResponse(
            TaskAssignment assignment)
        {
            return new TaskAssignmentResponse
            {
                Id = assignment.Id,
                TaskListId = assignment.TaskListId,
                FamilyMemberId = assignment.FamilyMemberId,
                AssignedAt = assignment.AssignedAt,
                DueDate = assignment.DueDate,
                Status = assignment.Status,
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
