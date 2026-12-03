using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Api.DTOs.Requests;
using HomeTask.HomeTask.Api.DTOs.Responses;
using HomeTask.HomeTask.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeTask.Api.Controllers
{
    /// <summary>
    /// Gerencia o cadastro, consulta, atualização e exclusão de tarefas.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TaskListController : ControllerBase
    {
        private readonly TaskService _taskService;

        /// <summary>
        /// Inicializa o controller de tarefas.
        /// </summary>
        public TaskListController(TaskService taskService)
        {
            _taskService = taskService;
        }

        /// <summary>
        /// Retorna todas as tarefas cadastradas.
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
        /// Busca uma tarefa pelo identificador.
        /// </summary>
        [HttpGet("{id}")]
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

        /// <summary>
        /// Cadastra uma nova tarefa.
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

        /// <summary>
        /// Atualiza os dados de uma tarefa existente.
        /// </summary>
        [HttpPut("{id}")]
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

        /// <summary>
        /// Atualiza somente o status de uma tarefa.
        /// </summary>
        [HttpPatch("{id}/status")]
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

        /// <summary>
        /// Exclui uma tarefa pelo identificador.
        /// </summary>
        [HttpDelete("{id}")]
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

        /// <summary>
        /// Converte a entidade em DTO de resposta.
        /// </summary>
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
