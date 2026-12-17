using HomeTask.Core.Domain.Entities;
using Microsoft.Extensions.Logging;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Api.DTOs.Responses;
using HomeTask.HomeTask.Core.Services;
using Microsoft.AspNetCore.Mvc;
using HomeTask.Core.Models.Responses;

namespace HomeTask.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskListController : ControllerBase
    {
        private readonly TaskService _taskService;

        private readonly ILogger<TaskListController> _logger;

        public TaskListController(
            TaskService taskService,
            ILogger<TaskListController> logger)
        {
            _taskService = taskService;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TaskListResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _taskService.GetAllAsync();

            var response = tasks.Select(MapToResponse);

            return Ok(response);
        }


        [HttpGet("paged")]
        [ProducesResponseType(typeof(PagedResponse<TaskListResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPaged(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sortBy = "NameTask",
            [FromQuery] string sortDirection = "asc",
            [FromQuery] string? filter = null)
        {
            _logger.LogInformation(
                "Recebida solicitação de consulta paginada de tarefas. Page: {Page}, PageSize: {PageSize}, SortBy: {SortBy}, SortDirection: {SortDirection}, Filter: {Filter}",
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
                    "Consulta paginada de tarefas concluída. Page: {Page}, TotalRecords: {TotalRecords}, TotalPages: {TotalPages}",
                    response.Page,
                    response.TotalRecords,
                    response.TotalPages);

                return Ok(response);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Parâmetros inválidos na consulta paginada de tarefas.");

                return BadRequest(CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Parâmetros inválidos",
                    exception.Message));
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao consultar tarefas com paginação.");

                throw;
            }
        }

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
                    "Tarefa não encontrada",
                    "Não foi encontrada uma tarefa com o identificador informado."));
            }

            return Ok(MapToResponse(task));
        }

        [HttpPost]
        [ProducesResponseType(typeof(TaskListResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(TaskListCreateRequest request)
        {
            try
            {
                var newTask = new TaskList(
                    request.NameTask,
                    request.Description,
                    request.DueDate
                );

                await _taskService.AddAsync(newTask);

                var response = MapToResponse(newTask);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newTask.Id },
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
        }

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
                    "Tarefa não encontrada",
                    "Não foi encontrada uma tarefa com o identificador informado."));
            }

            try
            {
                existingTask.NameTask = request.NameTask;
                existingTask.Description = request.Description;
                existingTask.DueDate = request.DueDate;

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

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(
            Guid id,
            UpdateTaskStatusRequest request)
        {
            try
            {
                var updated = await _taskService.UpdateStatusAsync(
                    id,
                    request.Status
                );

                if (!updated)
                {
                    return NotFound(CreateProblemDetails(
                        StatusCodes.Status404NotFound,
                        "Tarefa não encontrada",
                        "Não foi encontrada uma tarefa com o identificador informado."));
                }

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

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existingTask = await _taskService.GetByIdAsync(id);

            if (existingTask == null)
            {
                return NotFound(CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Tarefa não encontrada",
                    "Não foi encontrada uma tarefa com o identificador informado."));
            }

            await _taskService.DeleteAsync(id);

            return NoContent();
        }

        private static TaskListResponse MapToResponse(TaskList task)
        {
            return new TaskListResponse
            {
                Id = task.Id,
                NameTask = task.NameTask,
                Description = task.Description,
                CreatedAt = task.CreatedAt,
                DueDate = task.DueDate,
                Status = task.Status,
                IsActive = task.IsActive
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
