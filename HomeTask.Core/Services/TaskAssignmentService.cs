using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;
using HomeTask.HomeTask.Core.Enums;
using HomeTask.HomeTask.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace HomeTask.Core.Services
{
    public class TaskAssignmentService
    {
        private readonly ITaskAssignmentRepository _taskAssignmentRepository;
        private readonly ITaskRepository _taskRepository;
        private readonly IFamilyMemberRepository _familyMemberRepository;
        private readonly ILogger<TaskAssignmentService> _logger;

        private static readonly string[] AllowedSortFields =
        {
            "TaskName",
            "FamilyMemberName",
            "AssignedAt",
            "DueDate",
            "Status",
            "CompletedAt"
        };

        public TaskAssignmentService(
            ITaskAssignmentRepository taskAssignmentRepository,
            ITaskRepository taskRepository,
            IFamilyMemberRepository familyMemberRepository,
            ILogger<TaskAssignmentService> logger)
        {
            _taskAssignmentRepository = taskAssignmentRepository;
            _taskRepository = taskRepository;
            _familyMemberRepository = familyMemberRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<TaskAssignment>> GetAllAsync()
        {
            _logger.LogInformation(
                "Iniciando busca de todas as atribuições.");

            try
            {
                _logger.LogInformation(
                    "Entrando no repositório para buscar todas as atribuições.");

                var assignments =
                    await _taskAssignmentRepository.GetAllAsync();

                _logger.LogInformation(
                    "Saindo do repositório. Total de atribuições: {Count}.",
                    assignments.Count());

                return assignments;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao buscar todas as atribuições.");

                throw;
            }
        }

        public async Task<PagedResponse<TaskAssignmentPagedItem>> GetPagedAsync(
            int page,
            int pageSize,
            string? search,
            string? sortBy,
            string? sortDirection)
        {
            _logger.LogInformation(
                "Iniciando busca paginada de atribuições. Página: {Page}, Tamanho: {PageSize}.",
                page,
                pageSize);

            try
            {
                if (page < 1)
                {
                    throw new ArgumentException(
                        "A página deve ser maior que zero.");
                }

                if (pageSize < 1 || pageSize > 100)
                {
                    throw new ArgumentException(
                        "O tamanho da página deve estar entre 1 e 100.");
                }

                if (!string.IsNullOrWhiteSpace(sortBy) &&
                    !AllowedSortFields.Contains(
                        sortBy,
                        StringComparer.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Campo de ordenação inválido.");
                }

                if (!string.IsNullOrWhiteSpace(sortDirection) &&
                    !sortDirection.Equals(
                        "asc",
                        StringComparison.OrdinalIgnoreCase) &&
                    !sortDirection.Equals(
                        "desc",
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "A direção de ordenação deve ser 'asc' ou 'desc'.");
                }

                var normalizedSortBy = string.IsNullOrWhiteSpace(sortBy)
                    ? "AssignedAt"
                    : sortBy;

                var normalizedSortDirection =
                    string.IsNullOrWhiteSpace(sortDirection)
                        ? "asc"
                        : sortDirection;

                _logger.LogInformation(
                    "Entrando no repositório para buscar atribuições paginadas.");

                var result =
                    await _taskAssignmentRepository.GetPagedAsync(
                        page,
                        pageSize,
                        normalizedSortBy,
                        normalizedSortDirection,
                        search);

                var totalPages = (int)Math.Ceiling(
                    (double)result.TotalRecords / pageSize);

                _logger.LogInformation(
                    "Saindo do repositório. Total de registros: {TotalRecords}.",
                    result.TotalRecords);

                return new PagedResponse<TaskAssignmentPagedItem>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = result.TotalRecords,
                    TotalPages = totalPages,
                    Data = result.Data.ToList()
                };
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao buscar atribuições paginadas.");

                throw;
            }
        }

        public async Task<IEnumerable<TaskAssignmentPagedItem>> GetAllForExportAsync(
            string? search,
            string? sortBy,
            string? sortDirection)
        {
            _logger.LogInformation(
                "Iniciando busca de atribuições para exportação.");

            try
            {
                if (!string.IsNullOrWhiteSpace(sortBy) &&
                    !AllowedSortFields.Contains(
                        sortBy,
                        StringComparer.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Campo de ordenação inválido.");
                }

                if (!string.IsNullOrWhiteSpace(sortDirection) &&
                    !sortDirection.Equals(
                        "asc",
                        StringComparison.OrdinalIgnoreCase) &&
                    !sortDirection.Equals(
                        "desc",
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "A direção de ordenação deve ser 'asc' ou 'desc'.");
                }

                var normalizedSortBy = string.IsNullOrWhiteSpace(sortBy)
                    ? "AssignedAt"
                    : sortBy;

                var normalizedSortDirection =
                    string.IsNullOrWhiteSpace(sortDirection)
                        ? "asc"
                        : sortDirection;

                _logger.LogInformation(
                    "Entrando no repositório para buscar atribuições para exportação.");

                var assignments =
                    await _taskAssignmentRepository.GetAllForExportAsync(
                        normalizedSortBy,
                        normalizedSortDirection,
                        search);

                _logger.LogInformation(
                    "Saindo do repositório. Total de registros para exportação: {Count}.",
                    assignments.Count());

                return assignments;
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao buscar atribuições para exportação.");

                throw;
            }
        }

        public async Task<TaskAssignment?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation(
                "Iniciando busca de atribuição pelo ID: {Id}.",
                id);

            try
            {
                var assignment =
                    await _taskAssignmentRepository.GetByIdAsync(id);

                _logger.LogInformation(
                    "Busca finalizada. Atribuição encontrada: {Found}.",
                    assignment is not null);

                return assignment;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao buscar atribuição {Id}.",
                    id);

                throw;
            }
        }

        public async Task<IEnumerable<TaskAssignment>> GetByTaskIdAsync(
            Guid taskId)
        {
            _logger.LogInformation(
                "Iniciando busca de atribuições pela tarefa {TaskId}.",
                taskId);

            try
            {
                if (taskId == Guid.Empty)
                {
                    throw new ArgumentException(
                        "O ID da tarefa é obrigatório.");
                }

                var assignments =
                    await _taskAssignmentRepository.GetByTaskIdAsync(taskId);

                _logger.LogInformation(
                    "Busca finalizada. Total de atribuições: {Count}.",
                    assignments.Count());

                return assignments;
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao buscar atribuições da tarefa {TaskId}.",
                    taskId);

                throw;
            }
        }

        public async Task<IEnumerable<TaskAssignment>> GetByFamilyMemberIdAsync(
            Guid familyMemberId)
        {
            _logger.LogInformation(
                "Iniciando busca de atribuições pelo integrante {FamilyMemberId}.",
                familyMemberId);

            try
            {
                if (familyMemberId == Guid.Empty)
                {
                    throw new ArgumentException(
                        "O ID do integrante é obrigatório.");
                }

                var assignments =
                    await _taskAssignmentRepository.GetByFamilyMemberIdAsync(
                        familyMemberId);

                _logger.LogInformation(
                    "Busca finalizada. Total de atribuições: {Count}.",
                    assignments.Count());

                return assignments;
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao buscar atribuições do integrante {FamilyMemberId}.",
                    familyMemberId);

                throw;
            }
        }

        public async Task<TaskAssignment> AddAsync(
            TaskAssignment assignment)
        {
            _logger.LogInformation(
                "Iniciando cadastro de nova atribuição.");

            try
            {
                if (assignment is null)
                {
                    throw new ArgumentNullException(nameof(assignment));
                }

                if (assignment.TaskListId == Guid.Empty)
                {
                    throw new ArgumentException(
                        "A tarefa é obrigatória.");
                }

                if (assignment.FamilyMemberId == Guid.Empty)
                {
                    throw new ArgumentException(
                        "O integrante é obrigatório.");
                }

                if (assignment.DueDate == DateOnly.MinValue)
                {
                    throw new ArgumentException(
                        "A data de vencimento é obrigatória.");
                }

                _logger.LogInformation(
                    "Verificando tarefa {TaskId}.",
                    assignment.TaskListId);

                var task = await _taskRepository.GetByIdAsync(
                    assignment.TaskListId);

                if (task is null)
                {
                    throw new KeyNotFoundException(
                        "Tarefa não encontrada.");
                }

                if (!task.IsActive)
                {
                    throw new InvalidOperationException(
                        "Não é possível criar atribuições para uma tarefa inativa.");
                }

                _logger.LogInformation(
                    "Verificando integrante {FamilyMemberId}.",
                    assignment.FamilyMemberId);

                var familyMember =
                    await _familyMemberRepository.GetByIdAsync(
                        assignment.FamilyMemberId);

                if (familyMember is null)
                {
                    throw new KeyNotFoundException(
                        "Integrante não encontrado.");
                }

                assignment.Id = assignment.Id == Guid.Empty
                    ? Guid.NewGuid()
                    : assignment.Id;

                assignment.AssignedAt = DateTime.UtcNow;
                assignment.Status = TaskState.Pending;
                assignment.CompletedAt = null;

                _logger.LogInformation(
                    "Entrando no repositório para cadastrar a atribuição.");

                await _taskAssignmentRepository.AddAsync(assignment);

                _logger.LogInformation(
                    "Atribuição {AssignmentId} cadastrada com sucesso.",
                    assignment.Id);

                return assignment;
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is KeyNotFoundException ||
                ex is InvalidOperationException)
            {
                _logger.LogWarning(
                    ex,
                    "Cadastro de atribuição não realizado.");

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao cadastrar atribuição.");

                throw;
            }
        }

        // Mantido para compatibilidade com chamadas existentes.
        public async Task<bool> UpdateAsync(
            Guid id,
            Guid taskListId,
            Guid familyMemberId,
            bool markCompleted)
        {
            _logger.LogInformation(
                "Iniciando atualização da atribuição {Id}.",
                id);

            try
            {
                if (id == Guid.Empty)
                {
                    throw new ArgumentException(
                        "O ID da atribuição é obrigatório.");
                }

                var assignment =
                    await _taskAssignmentRepository.GetByIdAsync(id);

                if (assignment is null)
                {
                    return false;
                }

                assignment.TaskListId = taskListId;
                assignment.FamilyMemberId = familyMemberId;

                if (markCompleted)
                {
                    assignment.Status = TaskState.Completed;
                    assignment.CompletedAt ??= DateTime.UtcNow;
                }
                else
                {
                    assignment.Status = TaskState.Pending;
                    assignment.CompletedAt = null;
                }

                await UpdateAsync(assignment);

                _logger.LogInformation(
                    "Atribuição {Id} atualizada com sucesso.",
                    id);

                return true;
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is KeyNotFoundException ||
                ex is InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao atualizar atribuição {Id}.",
                    id);

                throw;
            }
        }

        public async Task UpdateAsync(TaskAssignment assignment)
        {
            _logger.LogInformation(
                "Iniciando atualização da atribuição {Id}.",
                assignment?.Id);

            try
            {
                if (assignment is null)
                {
                    throw new ArgumentNullException(nameof(assignment));
                }

                if (assignment.Id == Guid.Empty)
                {
                    throw new ArgumentException(
                        "O ID da atribuição é obrigatório.");
                }

                if (assignment.TaskListId == Guid.Empty)
                {
                    throw new ArgumentException(
                        "A tarefa é obrigatória.");
                }

                if (assignment.FamilyMemberId == Guid.Empty)
                {
                    throw new ArgumentException(
                        "O integrante é obrigatório.");
                }

                if (assignment.DueDate == DateOnly.MinValue)
                {
                    throw new ArgumentException(
                        "A data de vencimento é obrigatória.");
                }

                if (!Enum.IsDefined(typeof(TaskState), assignment.Status))
                {
                    throw new ArgumentException(
                        "Status da atribuição inválido.");
                }

                var existingAssignment =
                    await _taskAssignmentRepository.GetByIdAsync(
                        assignment.Id);

                if (existingAssignment is null)
                {
                    throw new KeyNotFoundException(
                        "Atribuição não encontrada.");
                }

                var task = await _taskRepository.GetByIdAsync(
                    assignment.TaskListId);

                if (task is null)
                {
                    throw new KeyNotFoundException(
                        "Tarefa não encontrada.");
                }

                if (existingAssignment.TaskListId != assignment.TaskListId &&
                    !task.IsActive)
                {
                    throw new InvalidOperationException(
                        "Não é possível vincular uma atribuição a uma tarefa inativa.");
                }

                var familyMember =
                    await _familyMemberRepository.GetByIdAsync(
                        assignment.FamilyMemberId);

                if (familyMember is null)
                {
                    throw new KeyNotFoundException(
                        "Integrante não encontrado.");
                }

                // A data original da atribuição não pode ser alterada.
                assignment.AssignedAt = existingAssignment.AssignedAt;

                // CompletedAt é controlado pelo servidor.
                if (assignment.Status == TaskState.Completed)
                {
                    assignment.CompletedAt =
                        existingAssignment.CompletedAt ?? DateTime.UtcNow;
                }
                else
                {
                    assignment.CompletedAt = null;
                }

                _logger.LogInformation(
                    "Entrando no repositório para atualizar atribuição {Id}.",
                    assignment.Id);

                await _taskAssignmentRepository.UpdateAsync(assignment);

                _logger.LogInformation(
                    "Atribuição {Id} atualizada com sucesso.",
                    assignment.Id);
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is KeyNotFoundException ||
                ex is InvalidOperationException)
            {
                _logger.LogWarning(
                    ex,
                    "Atualização da atribuição não realizada.");

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao atualizar atribuição {Id}.",
                    assignment?.Id);

                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            _logger.LogInformation(
                "Iniciando exclusão da atribuição {Id}.",
                id);

            try
            {
                if (id == Guid.Empty)
                {
                    throw new ArgumentException(
                        "O ID da atribuição é obrigatório.");
                }

                var assignment =
                    await _taskAssignmentRepository.GetByIdAsync(id);

                if (assignment is null)
                {
                    _logger.LogWarning(
                        "Atribuição {Id} não encontrada para exclusão.",
                        id);

                    return false;
                }

                _logger.LogInformation(
                    "Entrando no repositório para excluir atribuição {Id}.",
                    id);

                await _taskAssignmentRepository.DeleteAsync(id);

                _logger.LogInformation(
                    "Atribuição {Id} excluída com sucesso.",
                    id);

                return true;
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao excluir atribuição {Id}.",
                    id);

                throw;
            }
        }
    }
}
