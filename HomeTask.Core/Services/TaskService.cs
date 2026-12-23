using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;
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
                "Iniciando consulta de todas as atividades.");

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta de todas as atividades.");

                var tasks = (
                    await _taskRepository.GetAllAsync()
                ).ToList();

                _logger.LogInformation(
                    "Saída do repositório: consulta concluída. Total de atividades: {Total}",
                    tasks.Count);

                _logger.LogInformation(
                    "Consulta de todas as atividades finalizada com sucesso.");

                return tasks;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar todas as atividades.");

                throw;
            }
        }

        public async Task<PagedResponse<TaskList>> GetPagedAsync(
            int page,
            int pageSize,
            string sortBy,
            string sortDirection,
            string? filter)
        {
            _logger.LogInformation(
                "Iniciando consulta paginada de atividades. Página: {Page}, Tamanho: {PageSize}",
                page,
                pageSize);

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
                    "IsActive"
                };

                if (string.IsNullOrWhiteSpace(sortBy) ||
                    !allowedSortFields.Contains(
                        sortBy,
                        StringComparer.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Campo de ordenação inválido.");
                }

                if (string.IsNullOrWhiteSpace(sortDirection) ||
                    (!sortDirection.Equals(
                        "asc",
                        StringComparison.OrdinalIgnoreCase) &&
                     !sortDirection.Equals(
                        "desc",
                        StringComparison.OrdinalIgnoreCase)))
                {
                    throw new ArgumentException(
                        "A ordenação deve ser 'asc' ou 'desc'.");
                }

                _logger.LogDebug(
                    "Entrando no repositório: consulta paginada de atividades.");

                var (tasks, totalRecords) =
                    await _taskRepository.GetPagedAsync(
                        page,
                        pageSize,
                        sortBy,
                        sortDirection,
                        filter);

                _logger.LogInformation(
                    "Saída do repositório: consulta paginada concluída. Página: {Page}, Total de registros: {TotalRecords}",
                    page,
                    totalRecords);

                var totalPages = (int)Math.Ceiling(
                    (double)totalRecords / pageSize);

                var response = new PagedResponse<TaskList>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = totalPages,
                    Data = tasks.ToList()
                };

                _logger.LogInformation(
                    "Consulta paginada de atividades finalizada com sucesso.");

                return response;
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Consulta paginada de atividades não realizada devido a parâmetros inválidos.");

                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar atividades de forma paginada.");

                throw;
            }
        }

        public async Task<TaskList?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation(
                "Iniciando consulta de atividade. ID: {TaskId}",
                id);

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta de atividade {TaskId}.",
                    id);

                var task = await _taskRepository.GetByIdAsync(id);

                _logger.LogInformation(
                    "Saída do repositório: consulta concluída. ID: {TaskId}. Encontrada: {Found}",
                    id,
                    task != null);

                _logger.LogInformation(
                    "Consulta de atividade finalizada. ID: {TaskId}",
                    id);

                return task;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar atividade. ID: {TaskId}",
                    id);

                throw;
            }
        }

        public async Task AddAsync(TaskList task)
        {
            _logger.LogInformation(
                "Iniciando cadastro de atividade.");

            try
            {
                if (string.IsNullOrWhiteSpace(task.NameTask))
                {
                    _logger.LogWarning(
                        "Cadastro não realizado: nome da atividade não informado.");

                    throw new ArgumentException(
                        "O nome da atividade é obrigatório.");
                }

                _logger.LogDebug(
                    "Entrando no repositório: cadastro de atividade.");

                await _taskRepository.AddAsync(task);

                _logger.LogInformation(
                    "Saída do repositório: atividade cadastrada com sucesso. ID: {TaskId}",
                    task.Id);

                _logger.LogInformation(
                    "Cadastro de atividade finalizado com sucesso. ID: {TaskId}",
                    task.Id);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Cadastro de atividade não realizado devido a dados inválidos.");

                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao cadastrar atividade.");

                throw;
            }
        }

        public async Task UpdateAsync(TaskList task)
        {
            _logger.LogInformation(
                "Iniciando atualização de atividade. ID: {TaskId}",
                task.Id);

            try
            {
                if (task.Id == Guid.Empty)
                {
                    _logger.LogWarning(
                        "Atualização não realizada: identificador da atividade não informado.");

                    throw new ArgumentException(
                        "O identificador da atividade é obrigatório.");
                }

                if (string.IsNullOrWhiteSpace(task.NameTask))
                {
                    _logger.LogWarning(
                        "Atualização não realizada: nome da atividade não informado. ID: {TaskId}",
                        task.Id);

                    throw new ArgumentException(
                        "O nome da atividade é obrigatório.");
                }

                _logger.LogDebug(
                    "Entrando no repositório: atualização de atividade {TaskId}.",
                    task.Id);

                await _taskRepository.UpdateAsync(task);

                _logger.LogInformation(
                    "Saída do repositório: atividade atualizada com sucesso. ID: {TaskId}",
                    task.Id);

                _logger.LogInformation(
                    "Atualização de atividade finalizada com sucesso. ID: {TaskId}",
                    task.Id);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Atualização de atividade não realizada devido a dados inválidos. ID: {TaskId}",
                    task.Id);

                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao atualizar atividade. ID: {TaskId}",
                    task.Id);

                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            _logger.LogInformation(
                "Iniciando exclusão de atividade. ID: {TaskId}",
                id);

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta da atividade antes da exclusão. ID: {TaskId}",
                    id);

                var task = await _taskRepository.GetByIdAsync(id);

                if (task == null)
                {
                    _logger.LogWarning(
                        "Exclusão não realizada: atividade não encontrada. ID: {TaskId}",
                        id);

                    throw new KeyNotFoundException(
                        "Atividade não encontrada.");
                }

                _logger.LogDebug(
                    "Saída do repositório: atividade {TaskId} encontrada.",
                    id);

                _logger.LogDebug(
                    "Entrando no repositório: verificação de atribuições vinculadas à atividade {TaskId}.",
                    id);

                var hasAssignments =
                    await _taskRepository.HasAssignmentsAsync(id);

                _logger.LogDebug(
                    "Saída do repositório: verificação de atribuições concluída. Existem atribuições: {HasAssignments}",
                    hasAssignments);

                if (hasAssignments)
                {
                    _logger.LogWarning(
                        "Exclusão não realizada: existem atribuições vinculadas à atividade. ID: {TaskId}",
                        id);

                    return false;
                }

                _logger.LogDebug(
                    "Entrando no repositório: exclusão da atividade {TaskId}.",
                    id);

                await _taskRepository.DeleteAsync(id);

                _logger.LogInformation(
                    "Saída do repositório: atividade excluída com sucesso. ID: {TaskId}",
                    id);

                _logger.LogInformation(
                    "Exclusão de atividade finalizada com sucesso. ID: {TaskId}",
                    id);

                return true;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao excluir atividade. ID: {TaskId}",
                    id);

                throw;
            }
        }
    }
}