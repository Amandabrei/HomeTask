using HomeTask.Core.Domain.Entities;
using HomeTask.Core.Models.Responses;
using HomeTask.HomeTask.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Text.RegularExpressions;

namespace HomeTask.HomeTask.Core.Services
{
    public class FamilyMemberService
    {
        private readonly IFamilyMemberRepository _familyMemberRepository;
        private readonly ILogger<FamilyMemberService> _logger;

        public FamilyMemberService(
            IFamilyMemberRepository familyMemberRepository,
            ILogger<FamilyMemberService> logger)
        {
            _familyMemberRepository = familyMemberRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<FamilyMember>> GetAllAsync()
        {
            _logger.LogInformation(
                "Iniciando consulta de todos os membros da família.");

            var members = await _familyMemberRepository.GetAllAsync();

            _logger.LogInformation(
                "Consulta de membros concluída.");

            return members;
        }

        public async Task<PagedResponse<FamilyMember>>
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
                "Name",
                "Email",
                "Whatsapp",
                "CreatedAt",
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

            var (members, totalRecords) =
                await _familyMemberRepository.GetPagedAsync(
                    page,
                    pageSize,
                    sortBy,
                    sortDirection,
                    filter);

            var totalPages = (int)Math.Ceiling(
                (double)totalRecords / pageSize);

            _logger.LogInformation(
                "Consulta paginada de membros concluída. Página: {Page}, Total de registros: {TotalRecords}",
                page,
                totalRecords);

            return new PagedResponse<FamilyMember>
            {
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                Data = members.ToList()
            };
        }

        public async Task<FamilyMember?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation(
                "Consultando membro da família. ID: {FamilyMemberId}",
                id);

            return await _familyMemberRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(FamilyMember familyMember)
        {
            try
            {
                _logger.LogInformation(
                    "Iniciando cadastro de membro da família.");

                await ValidateNameAsync(familyMember.Name);

                familyMember.Email = await ValidateEmailAsync(
                    familyMember.Email);

                familyMember.Whatsapp = await ValidateWhatsappAsync(
                    familyMember.Whatsapp);

                await _familyMemberRepository.AddAsync(familyMember);

                _logger.LogInformation(
                    "Membro da família cadastrado com sucesso. ID: {FamilyMemberId}",
                    familyMember.Id);
            }
            catch (DuplicateNameException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Cadastro não realizado: nome duplicado.");

                throw;
            }
            catch (DuplicateEmailException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Cadastro não realizado: e-mail duplicado.");

                throw;
            }
            catch (DuplicateWhatsappException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Cadastro não realizado: WhatsApp duplicado.");

                throw;
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Cadastro não realizado: dados inválidos.");

                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao cadastrar membro da família.");

                throw;
            }
        }

        public async Task UpdateAsync(FamilyMember familyMember)
        {
            try
            {
                _logger.LogInformation(
                    "Iniciando atualização de membro da família. ID: {FamilyMemberId}",
                    familyMember.Id);

                await ValidateNameAsync(familyMember.Name, familyMember.Id);

                familyMember.Whatsapp = await ValidateWhatsappAsync(
                    familyMember.Whatsapp,
                    familyMember.Id);

                familyMember.Email = await ValidateEmailAsync(
                    familyMember.Email,
                    familyMember.Id);

                await _familyMemberRepository.UpdateAsync(familyMember);

                _logger.LogInformation(
                    "Membro da família atualizado com sucesso. ID: {FamilyMemberId}",
                    familyMember.Id);
            }
            catch (DuplicateNameException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Atualização não realizada: nome duplicado. ID: {FamilyMemberId}",
                    familyMember.Id);

                throw;
            }
            catch (DuplicateEmailException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Atualização não realizada: e-mail duplicado. ID: {FamilyMemberId}",
                    familyMember.Id);

                throw;
            }
            catch (DuplicateWhatsappException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Atualização não realizada: WhatsApp duplicado. ID: {FamilyMemberId}",
                    familyMember.Id);

                throw;
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Atualização não realizada: dados inválidos. ID: {FamilyMemberId}",
                    familyMember.Id);

                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao atualizar membro da família. ID: {FamilyMemberId}",
                    familyMember.Id);

                throw;
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            _logger.LogInformation(
                "Iniciando exclusão de membro da família. ID: {FamilyMemberId}",
                id);

            await _familyMemberRepository.DeleteAsync(id);

            _logger.LogInformation(
                "Exclusão de membro concluída. ID: {FamilyMemberId}",
                id);
        }

        private async Task ValidateNameAsync(string? name, Guid? currentMemberId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("O nome é obrigatório.");

            var normalizedName = name.Trim();

            if (normalizedName.Length < 2)
                throw new ArgumentException("O nome deve ter pelo menos 2 caracteres.");

            var existingMember = await _familyMemberRepository
                .GetByNameAsync(normalizedName);

            if (existingMember != null && existingMember.Id != currentMemberId)
                throw new DuplicateNameException(
                    "Este nome já está cadastrado para outro integrante.");
        }

        private async Task<string?> ValidateEmailAsync(
            string? email,
            Guid? currentMemberId = null)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            email = email.Trim().ToLowerInvariant();

            if (!Regex.IsMatch(
                email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException(
                    "O e-mail informado é inválido.");
            }

            var existingMember =
                await _familyMemberRepository.GetByEmailAsync(email);

            if (existingMember != null &&
                existingMember.Id != currentMemberId)
            {
                throw new DuplicateEmailException(
                    "Este e-mail já está cadastrado para outro integrante.");
            }

            return email;
        }

        private async Task<string> ValidateWhatsappAsync(
            string? whatsapp,
            Guid? currentMemberId = null)
        {
            if (string.IsNullOrWhiteSpace(whatsapp))
            {
                throw new ArgumentException(
                    "O WhatsApp é obrigatório.");
            }

            var normalizedWhatsapp = Regex.Replace(
                whatsapp.Trim(),
                @"[\s()+-]",
                "");

            if (!Regex.IsMatch(
                normalizedWhatsapp,
                @"^\d{10,15}$"))
            {
                throw new ArgumentException(
                    "O número de WhatsApp deve conter entre 10 e 15 dígitos, incluindo o código do país.");
            }

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta para verificar duplicidade de WhatsApp.");

                var existingMember =
                    await _familyMemberRepository.GetByWhatsappAsync(
                        normalizedWhatsapp);

                _logger.LogDebug(
                    "Saída do repositório: consulta de duplicidade de WhatsApp concluída. Encontrado: {Found}",
                    existingMember != null);

                if (existingMember != null &&
                    existingMember.Id != currentMemberId)
                {
                    _logger.LogWarning(
                        "Tentativa de cadastro ou atualização com WhatsApp já existente. ID atual: {FamilyMemberId}",
                        currentMemberId);

                    throw new DuplicateWhatsappException(
                        "Este WhatsApp já está cadastrado para outro integrante.");
                }

                return normalizedWhatsapp;
            }
            catch (DuplicateWhatsappException)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar WhatsApp no repositório durante a validação.");

                throw;
            }
        }

        public class DuplicateNameException : Exception
        {
            public DuplicateNameException(string message) : base(message)
            {
            }
        }

        public class DuplicateEmailException : Exception
        {
            public DuplicateEmailException(string message)
                : base(message)
            {
            }
        }

        public class DuplicateWhatsappException : Exception
        {
            public DuplicateWhatsappException(string message)
                : base(message)
            {
            }
        }
    }
}
