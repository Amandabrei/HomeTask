using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;
using HomeTask.HomeTask.Core.Enums;
using HomeTask.HomeTask.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace HomeTask.HomeTask.Core.Services
{
    public class TaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ILogger<TaskService> _logger;

        public TaskService(
            ITaskRepository taskRepository,
            ILogger<TaskService> logger)
        {
            _taskRepository = taskRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<TaskList>> GetAllAsync()
        {
            _logger.LogInformation(
                "Iniciando consulta de todas as tarefas.");

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta de todas as tarefas.");

                var tasks = (
                    await _taskRepository.GetAllAsync()
                ).ToList();

                _logger.LogInformation(
                    "Saída do repositório: consulta concluída. Total de tarefas: {Total}",
                    tasks.Count);

                return tasks;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar todas as tarefas.");

                throw;
            }
        }


        public async Task<PagedResponse<TaskList>>
            GetPagedAsync(
                int page,
                int pageSize,
                string sortBy,
                string sortDirection,
                string? filter)
        {
            _logger.LogInformation(
                "Iniciando consulta paginada de tarefas.");

            try
            {
                if (page < 1)
                {
                    throw new ArgumentException(
                        "A página precisa ser maior que zero.");
                }

                if (pageSize < 1 || pageSize > 100)
                {
                    throw new ArgumentException(
                        "O tamanho da página deve ser entre 1 e 100.");
                }

                var allowedSortFields = new[]
                {
            "NameTask",
            "Description",
            "CreatedAt",
            "DueDate",
            "Status",
            "IsActive"
        };

                if (!allowedSortFields.Contains(
                    sortBy,
                    StringComparer.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Campo de ordenação inválido.");
                }

                if (!sortDirection.Equals(
                    "asc",
                    StringComparison.OrdinalIgnoreCase) &&
                    !sortDirection.Equals(
                    "desc",
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "A ordenação deve ser 'asc' ou 'desc'.");
                }

                _logger.LogDebug(
                    "Entrando no repositório: consulta paginada de tarefas.");

                var (tasks, totalRecords) =
                    await _taskRepository.GetPagedAsync(
                        page,
                        pageSize,
                        sortBy,
                        sortDirection,
                        filter);

                var totalPages = (int)Math.Ceiling(
                    (double)totalRecords / pageSize);

                _logger.LogInformation(
                    "Saída do repositório: consulta paginada concluída. Página: {Page}, Total de registros: {TotalRecords}",
                    page,
                    totalRecords);

                return new PagedResponse<TaskList>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = totalPages,
                    Data = tasks.ToList()
                };
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Consulta paginada de tarefas não realizada devido a parâmetros inválidos.");

                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar tarefas de forma paginada.");

                throw;
            }
        }


        public async Task<TaskList?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation(
                "Iniciando consulta de tarefa. ID: {TaskId}",
                id);

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta de tarefa {TaskId}.",
                    id);

                var task = await _taskRepository.GetByIdAsync(id);

                _logger.LogInformation(
                    "Saída do repositório: consulta concluída. ID: {TaskId}. Encontrada: {Found}",
                    id,
                    task != null);

                return task;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar tarefa. ID: {TaskId}",
                    id);

                throw;
            }
        }

        public async Task AddAsync(TaskList task)
        {
            _logger.LogInformation(
                "Iniciando cadastro de tarefa.");

            try
            {
                if (string.IsNullOrWhiteSpace(task.NameTask))
                {
                    _logger.LogWarning(
                        "Cadastro não realizado: nome da tarefa não informado.");

                    throw new ArgumentException(
                        "O nome da tarefa é obrigatório.");
                }

                if (task.DueDate < DateOnly.FromDateTime(DateTime.Now))
                {
                    _logger.LogWarning(
                        "Cadastro não realizado: data de vencimento no passado.");

                    throw new ArgumentException(
                        "A data de vencimento não pode estar no passado.");
                }

                _logger.LogDebug(
                    "Entrando no repositório: cadastro de tarefa.");

                await _taskRepository.AddAsync(task);

                _logger.LogInformation(
                    "Saída do repositório: tarefa cadastrada com sucesso. ID: {TaskId}",
                    task.Id);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Cadastro de tarefa não realizado devido a dados inválidos.");

                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao cadastrar tarefa.");

                throw;
            }
        }

        public async Task UpdateAsync(TaskList task)
        {
            _logger.LogInformation(
                "Iniciando atualização de tarefa. ID: {TaskId}",
                task.Id);

            try
            {
                if (string.IsNullOrWhiteSpace(task.NameTask))
                {
                    _logger.LogWarning(
                        "Atualização não realizada: nome da tarefa não informado. ID: {TaskId}",
                        task.Id);

                    throw new ArgumentException(
                        "O nome da tarefa é obrigatório.");
                }

                if (task.DueDate < DateOnly.FromDateTime(DateTime.Now))
                {
                    _logger.LogWarning(
                        "Atualização não realizada: data de vencimento no passado. ID: {TaskId}",
                        task.Id);

                    throw new ArgumentException(
                        "A data de vencimento não pode estar no passado.");
                }

                _logger.LogDebug(
                    "Entrando no repositório: atualização de tarefa {TaskId}.",
                    task.Id);

                await _taskRepository.UpdateAsync(task);

                _logger.LogInformation(
                    "Saída do repositório: tarefa atualizada com sucesso. ID: {TaskId}",
                    task.Id);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Atualização de tarefa não realizada devido a dados inválidos. ID: {TaskId}",
                    task.Id);

                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao atualizar tarefa. ID: {TaskId}",
                    task.Id);

                throw;
            }
        }

        public async Task<bool> UpdateStatusAsync(
            Guid id,
            TaskState status)
        {
            _logger.LogInformation(
                "Iniciando atualização de status da tarefa {TaskId}.",
                id);

            try
            {
                if (!Enum.IsDefined(status))
                {
                    _logger.LogWarning(
                        "Atualização não realizada: status inválido. ID: {TaskId}",
                        id);

                    throw new ArgumentException("Status inválido.");
                }

                _logger.LogDebug(
                    "Entrando no repositório: consulta da tarefa {TaskId} antes da atualização do status.",
                    id);

                var existingTask =
                    await _taskRepository.GetByIdAsync(id);

                if (existingTask == null)
                {
                    _logger.LogWarning(
                        "Atualização de status não realizada: tarefa não encontrada. ID: {TaskId}",
                        id);

                    return false;
                }

                _logger.LogDebug(
                    "Saída do repositório: tarefa {TaskId} encontrada.",
                    id);

                var previousStatus = existingTask.Status;

                existingTask.Status = status;

                _logger.LogDebug(
                    "Entrando no repositório: atualização do status da tarefa {TaskId}.",
                    id);

                await _taskRepository.UpdateAsync(existingTask);

                _logger.LogInformation(
                    "Saída do repositório: status atualizado com sucesso. ID: {TaskId}. Status anterior: {PreviousStatus}. Novo status: {NewStatus}",
                    id,
                    previousStatus,
                    status);

                return true;
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Atualização de status não realizada devido a dados inválidos. ID: {TaskId}",
                    id);

                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao atualizar status da tarefa. ID: {TaskId}",
                    id);

                throw;
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            _logger.LogInformation(
                "Iniciando exclusão de tarefa. ID: {TaskId}",
                id);

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta da tarefa antes da exclusão. ID: {TaskId}",
                    id);

                var task = await _taskRepository.GetByIdAsync(id);

                if (task == null)
                {
                    _logger.LogWarning(
                        "Exclusão não realizada: tarefa não encontrada. ID: {TaskId}",
                        id);

                    throw new KeyNotFoundException(
                        "Tarefa não encontrada.");
                }

                _logger.LogDebug(
                    "Saída do repositório: tarefa {TaskId} encontrada.",
                    id);

                _logger.LogDebug(
                    "Entrando no repositório: exclusão da tarefa {TaskId}.",
                    id);

                await _taskRepository.DeleteAsync(id);

                _logger.LogInformation(
                    "Saída do repositório: tarefa excluída com sucesso. ID: {TaskId}",
                    id);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao excluir tarefa. ID: {TaskId}",
                    id);

                throw;
            }
        }
    }
}
