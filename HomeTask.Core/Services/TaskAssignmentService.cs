using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;
using HomeTask.HomeTask.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace HomeTask.HomeTask.Core.Services
{
    public class TaskAssignmentService
    {
        private readonly ITaskAssignmentRepository _assignmentRepository;
        private readonly ITaskRepository _taskRepository;
        private readonly IFamilyMemberRepository _familyMemberRepository;
        private readonly ILogger<TaskAssignmentService> _logger;

        public TaskAssignmentService(
            ITaskAssignmentRepository assignmentRepository,
            ITaskRepository taskRepository,
            IFamilyMemberRepository familyMemberRepository,
            ILogger<TaskAssignmentService> logger)
        {
            _assignmentRepository = assignmentRepository;
            _taskRepository = taskRepository;
            _familyMemberRepository = familyMemberRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<TaskAssignment>> GetAllAsync()
        {
            _logger.LogInformation(
                "Iniciando consulta de todas as atribuições.");

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta de todas as atribuições.");

                var assignments = (
                    await _assignmentRepository.GetAllAsync()
                ).ToList();

                _logger.LogInformation(
                    "Saída do repositório: consulta concluída. Total de atribuições: {Total}",
                    assignments.Count);

                return assignments;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar todas as atribuições.");

                throw;
            }
        }


        public async Task<PagedResponse<TaskAssignmentPagedItem>>
            GetPagedAsync(
                int page,
                int pageSize,
                string sortBy,
                string sortDirection,
                string? filter)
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
        "TaskName",
        "FamilyMemberName",
        "AssignedAt",
        "CompletedAt"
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

            _logger.LogInformation(
                "Iniciando consulta paginada de atribuições. Página: {Page}, Tamanho: {PageSize}",
                page,
                pageSize);

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta paginada de atribuições.");

                var (assignments, totalRecords) =
                    await _assignmentRepository.GetPagedAsync(
                        page,
                        pageSize,
                        sortBy,
                        sortDirection,
                        filter);

                var totalPages = (int)Math.Ceiling(
                    (double)totalRecords / pageSize);

                _logger.LogInformation(
                    "Consulta paginada de atribuições concluída. Página: {Page}, Total de registros: {TotalRecords}",
                    page,
                    totalRecords);

                return new PagedResponse<TaskAssignmentPagedItem>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = totalPages,
                    Data = assignments.ToList()
                };
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar atribuições paginadas.");

                throw;
            }
        }


        public async Task<IEnumerable<TaskAssignmentPagedItem>> GetAllForExportAsync(
            string sortBy,
            string sortDirection,
            string? filter)
        {
            var allowedSortFields = new[]
            {
        "TaskName",
        "FamilyMemberName",
        "AssignedAt",
        "CompletedAt"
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

            _logger.LogInformation(
                "Iniciando consulta de atribuições para exportação. Ordenação: {SortBy}, Direção: {SortDirection}",
                sortBy,
                sortDirection);

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta completa de atribuições para exportação.");

                var assignments = (
                    await _assignmentRepository.GetAllForExportAsync(
                        sortBy,
                        sortDirection,
                        filter)
                ).ToList();

                _logger.LogInformation(
                    "Consulta para exportação concluída. Total de atribuições: {Total}",
                    assignments.Count);

                return assignments;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar atribuições para exportação.");

                throw;
            }
        }


        public async Task<TaskAssignment?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation(
                "Iniciando consulta de atribuição. ID: {AssignmentId}",
                id);

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta de atribuição {AssignmentId}.",
                    id);

                var assignment =
                    await _assignmentRepository.GetByIdAsync(id);

                _logger.LogInformation(
                    "Saída do repositório: consulta concluída. ID: {AssignmentId}. Encontrada: {Found}",
                    id,
                    assignment != null);

                return assignment;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar atribuição. ID: {AssignmentId}",
                    id);

                throw;
            }
        }

        public async Task<IEnumerable<TaskAssignment>> GetByTaskIdAsync(
            Guid taskListId)
        {
            _logger.LogInformation(
                "Iniciando consulta de atribuições da tarefa {TaskId}.",
                taskListId);

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta da tarefa {TaskId}.",
                    taskListId);

                var task = await _taskRepository.GetByIdAsync(taskListId);

                if (task == null)
                {
                    _logger.LogWarning(
                        "Consulta não realizada: tarefa não encontrada. ID: {TaskId}",
                        taskListId);

                    throw new KeyNotFoundException(
                        "Não foi encontrada uma tarefa com o identificador informado.");
                }

                _logger.LogDebug(
                    "Saída do repositório: tarefa {TaskId} encontrada.",
                    taskListId);

                _logger.LogDebug(
                    "Entrando no repositório: consulta das atribuições da tarefa {TaskId}.",
                    taskListId);

                var assignments = (
                    await _assignmentRepository.GetByTaskIdAsync(taskListId)
                ).ToList();

                _logger.LogInformation(
                    "Saída do repositório: consulta concluída para a tarefa {TaskId}. Total de atribuições: {Total}",
                    taskListId,
                    assignments.Count);

                return assignments;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar atribuições da tarefa {TaskId}.",
                    taskListId);

                throw;
            }
        }

        public async Task<IEnumerable<TaskAssignment>> GetByFamilyMemberIdAsync(
            Guid familyMemberId)
        {
            _logger.LogInformation(
                "Iniciando consulta de atribuições do integrante {FamilyMemberId}.",
                familyMemberId);

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta do integrante {FamilyMemberId}.",
                    familyMemberId);

                var familyMember =
                    await _familyMemberRepository.GetByIdAsync(familyMemberId);

                if (familyMember == null)
                {
                    _logger.LogWarning(
                        "Consulta não realizada: integrante não encontrado. ID: {FamilyMemberId}",
                        familyMemberId);

                    throw new KeyNotFoundException(
                        "Não foi encontrado um integrante da família com o identificador informado.");
                }

                _logger.LogDebug(
                    "Saída do repositório: integrante {FamilyMemberId} encontrado.",
                    familyMemberId);

                _logger.LogDebug(
                    "Entrando no repositório: consulta das atribuições do integrante {FamilyMemberId}.",
                    familyMemberId);

                var assignments = (
                    await _assignmentRepository.GetByFamilyMemberIdAsync(familyMemberId)
                ).ToList();

                _logger.LogInformation(
                    "Saída do repositório: consulta concluída para o integrante {FamilyMemberId}. Total de atribuições: {Total}",
                    familyMemberId,
                    assignments.Count);

                return assignments;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar atribuições do integrante {FamilyMemberId}.",
                    familyMemberId);

                throw;
            }
        }

        public async Task AddAsync(TaskAssignment assignment)
        {
            _logger.LogInformation(
                "Iniciando cadastro de atribuição de tarefa.");

            try
            {
                if (assignment.TaskListId == Guid.Empty)
                {
                    _logger.LogWarning(
                        "Cadastro de atribuição não realizado: identificador da tarefa não informado.");

                    throw new ArgumentException(
                        "O identificador da tarefa é obrigatório.");
                }

                if (assignment.FamilyMemberId == Guid.Empty)
                {
                    _logger.LogWarning(
                        "Cadastro de atribuição não realizado: identificador do integrante não informado.");

                    throw new ArgumentException(
                        "O identificador do integrante da família é obrigatório.");
                }

                _logger.LogDebug(
                    "Entrando no repositório: validação da tarefa {TaskId}.",
                    assignment.TaskListId);

                var task =
                    await _taskRepository.GetByIdAsync(assignment.TaskListId);

                if (task == null)
                {
                    _logger.LogWarning(
                        "Cadastro não realizado: tarefa inexistente. ID: {TaskId}",
                        assignment.TaskListId);

                    throw new KeyNotFoundException(
                        "A tarefa informada não existe. Verifique o TaskListId.");
                }

                _logger.LogDebug(
                    "Saída do repositório: tarefa {TaskId} encontrada.",
                    assignment.TaskListId);

                _logger.LogDebug(
                    "Entrando no repositório: validação do integrante {FamilyMemberId}.",
                    assignment.FamilyMemberId);

                var familyMember =
                    await _familyMemberRepository.GetByIdAsync(
                        assignment.FamilyMemberId);

                if (familyMember == null)
                {
                    _logger.LogWarning(
                        "Cadastro não realizado: integrante inexistente. ID: {FamilyMemberId}",
                        assignment.FamilyMemberId);

                    throw new KeyNotFoundException(
                        "O integrante informado não existe. Verifique o FamilyMemberId.");
                }

                _logger.LogDebug(
                    "Saída do repositório: integrante {FamilyMemberId} encontrado.",
                    assignment.FamilyMemberId);

                _logger.LogDebug(
                    "Entrando no repositório: cadastro da atribuição.");

                await _assignmentRepository.AddAsync(assignment);

                _logger.LogInformation(
                    "Saída do repositório: atribuição cadastrada com sucesso. ID: {AssignmentId}. Tarefa: {TaskId}. Integrante: {FamilyMemberId}",
                    assignment.Id,
                    assignment.TaskListId,
                    assignment.FamilyMemberId);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Cadastro de atribuição não realizado devido a dados inválidos.");

                throw;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao cadastrar atribuição de tarefa.");

                throw;
            }
        }

        public async Task UpdateAsync(TaskAssignment assignment)
        {
            _logger.LogInformation(
                "Iniciando atualização de atribuição. ID: {AssignmentId}",
                assignment.Id);

            try
            {
                if (assignment.TaskListId == Guid.Empty)
                {
                    _logger.LogWarning(
                        "Atualização não realizada: identificador da tarefa não informado.");

                    throw new ArgumentException(
                        "O identificador da tarefa é obrigatório.");
                }

                if (assignment.FamilyMemberId == Guid.Empty)
                {
                    _logger.LogWarning(
                        "Atualização não realizada: identificador do integrante não informado.");

                    throw new ArgumentException(
                        "O identificador do integrante da família é obrigatório.");
                }

                _logger.LogDebug(
                    "Entrando no repositório: validação da tarefa {TaskId}.",
                    assignment.TaskListId);

                var task =
                    await _taskRepository.GetByIdAsync(assignment.TaskListId);

                if (task == null)
                {
                    _logger.LogWarning(
                        "Atualização não realizada: tarefa inexistente. ID: {TaskId}",
                        assignment.TaskListId);

                    throw new KeyNotFoundException(
                        "A tarefa informada não existe. Verifique o TaskListId.");
                }

                _logger.LogDebug(
                    "Saída do repositório: tarefa {TaskId} encontrada.",
                    assignment.TaskListId);

                _logger.LogDebug(
                    "Entrando no repositório: validação do integrante {FamilyMemberId}.",
                    assignment.FamilyMemberId);

                var familyMember =
                    await _familyMemberRepository.GetByIdAsync(
                        assignment.FamilyMemberId);

                if (familyMember == null)
                {
                    _logger.LogWarning(
                        "Atualização não realizada: integrante inexistente. ID: {FamilyMemberId}",
                        assignment.FamilyMemberId);

                    throw new KeyNotFoundException(
                        "O integrante informado não existe. Verifique o FamilyMemberId.");
                }

                _logger.LogDebug(
                    "Saída do repositório: integrante {FamilyMemberId} encontrado.",
                    assignment.FamilyMemberId);

                _logger.LogDebug(
                    "Entrando no repositório: atualização da atribuição {AssignmentId}.",
                    assignment.Id);

                await _assignmentRepository.UpdateAsync(assignment);

                _logger.LogInformation(
                    "Saída do repositório: atribuição atualizada com sucesso. ID: {AssignmentId}",
                    assignment.Id);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Atualização de atribuição não realizada devido a dados inválidos. ID: {AssignmentId}",
                    assignment.Id);

                throw;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao atualizar atribuição. ID: {AssignmentId}",
                    assignment.Id);

                throw;
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            _logger.LogInformation(
                "Iniciando exclusão de atribuição. ID: {AssignmentId}",
                id);

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta da atribuição antes da exclusão. ID: {AssignmentId}",
                    id);

                var assignment =
                    await _assignmentRepository.GetByIdAsync(id);

                if (assignment == null)
                {
                    _logger.LogWarning(
                        "Exclusão não realizada: atribuição não encontrada. ID: {AssignmentId}",
                        id);

                    throw new KeyNotFoundException(
                        "Atribuição não encontrada.");
                }

                _logger.LogDebug(
                    "Saída do repositório: atribuição {AssignmentId} encontrada.",
                    id);

                _logger.LogDebug(
                    "Entrando no repositório: exclusão da atribuição {AssignmentId}.",
                    id);

                await _assignmentRepository.DeleteAsync(id);

                _logger.LogInformation(
                    "Saída do repositório: atribuição excluída com sucesso. ID: {AssignmentId}",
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
                    "Erro inesperado ao excluir atribuição. ID: {AssignmentId}",
                    id);

                throw;
            }
        }
    }
}
