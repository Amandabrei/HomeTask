using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Api.DTOs.Responses;
using HomeTask.HomeTask.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeTask.Api.Controllers
{
    /// <summary>
    /// Gerencia os cadastros de atividades disponíveis para atribuição.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TaskListController : ControllerBase
    {
        private readonly TaskService _taskService;
        private readonly ILogger<TaskListController> _logger;

        /// <summary>
        /// Inicializa o controller de atividades.
        /// </summary>
        public TaskListController(
            TaskService taskService,
            ILogger<TaskListController> logger)
        {
            _taskService = taskService;
            _logger = logger;
        }

        /// <summary>
        /// Retorna todas as atividades cadastradas.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TaskListResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _taskService.GetAllAsync();

            var response = tasks.Select(MapToResponse);

            return Ok(response);
        }

        /// <summary>
        /// Retorna as atividades de forma paginada, permitindo filtros e ordenação.
        /// </summary>
        [HttpGet("paged")]
        [ProducesResponseType(typeof(PagedResponse<TaskListResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPaged(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sortBy = "NameTask",
            [FromQuery] string sortDirection = "asc",
            [FromQuery] string? filter = null)
        {
            _logger.LogInformation(
                "Recebida solicitação de consulta paginada de atividades. Page: {Page}, PageSize: {PageSize}, SortBy: {SortBy}, SortDirection: {SortDirection}, Filter: {Filter}",
                page,
                pageSize,
                sortBy,
                sortDirection,
                filter);

            try
            {
                var result = await _taskService.GetPagedAsync(
                    page,
                    pageSize,
                    sortBy,
                    sortDirection,
                    filter);

                var response = new PagedResponse<TaskListResponse>
                {
                    Page = result.Page,
                    PageSize = result.PageSize,
                    TotalRecords = result.TotalRecords,
                    TotalPages = result.TotalPages,
                    Data = result.Data.Select(MapToResponse).ToList()
                };

                _logger.LogInformation(
                    "Consulta paginada de atividades concluída. Page: {Page}, TotalRecords: {TotalRecords}, TotalPages: {TotalPages}",
                    response.Page,
                    response.TotalRecords,
                    response.TotalPages);

                return Ok(response);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Parâmetros inválidos na consulta paginada de atividades.");

                return BadRequest(CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Parâmetros inválidos",
                    exception.Message));
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao consultar atividades com paginação.");

                throw;
            }
        }

        /// <summary>
        /// Retorna uma atividade pelo seu identificador.
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(TaskListResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var task = await _taskService.GetByIdAsync(id);

            if (task == null)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Atividade não encontrada",
                    "Não foi encontrada uma atividade com o identificador informado."));
            }

            return Ok(MapToResponse(task));
        }

        /// <summary>
        /// Cadastra uma nova atividade.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(TaskListResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(TaskListCreateRequest request)
        {
            try
            {
                var newTask = new TaskList(
                    request.NameTask,
                    request.Description);

                await _taskService.AddAsync(newTask);

                var response = MapToResponse(newTask);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newTask.Id },
                    response);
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
        /// Atualiza os dados cadastrais de uma atividade.
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            Guid id,
            TaskListUpdateRequest request)
        {
            var existingTask = await _taskService.GetByIdAsync(id);

            if (existingTask == null)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Atividade não encontrada",
                    "Não foi encontrada uma atividade com o identificador informado."));
            }

            try
            {
                existingTask.NameTask = request.NameTask;
                existingTask.Description = request.Description;

                await _taskService.UpdateAsync(existingTask);

                return NoContent();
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
        /// Exclui uma atividade que não possua atribuições vinculadas.
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existingTask = await _taskService.GetByIdAsync(id);

            if (existingTask == null)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Atividade não encontrada",
                    "Não foi encontrada uma atividade com o identificador informado."));
            }

            var deleted = await _taskService.DeleteAsync(id);

            if (!deleted)
            {
                return Conflict(CreateProblemDetails(
                    StatusCodes.Status409Conflict,
                    "Não foi possível excluir a atividade",
                    "Existem atribuições vinculadas a esta atividade. Não é possível excluí-la."));
            }

            return NoContent();
        }

        /// <summary>
        /// Converte uma entidade de atividade para o modelo de resposta da API.
        /// </summary>
        private static TaskListResponse MapToResponse(TaskList task)
        {
            return new TaskListResponse
            {
                Id = task.Id,
                NameTask = task.NameTask,
                Description = task.Description,
                CreatedAt = task.CreatedAt,
                IsActive = task.IsActive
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
