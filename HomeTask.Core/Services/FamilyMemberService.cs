using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Interfaces;
using Microsoft.Extensions.Logging;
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
                "Iniciando consulta de todos os integrantes da família.");

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta de todos os integrantes.");

                var familyMembers = (
                    await _familyMemberRepository.GetAllAsync()
                ).ToList();

                _logger.LogInformation(
                    "Saída do repositório: consulta concluída. Total de integrantes encontrados: {Total}",
                    familyMembers.Count);

                return familyMembers;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar todos os integrantes da família.");

                throw;
            }
        }

        public async Task<FamilyMember?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation(
                "Iniciando consulta de integrante. ID: {FamilyMemberId}",
                id);

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta de integrante {FamilyMemberId}.",
                    id);

                var familyMember =
                    await _familyMemberRepository.GetByIdAsync(id);

                _logger.LogInformation(
                    "Saída do repositório: consulta concluída. ID: {FamilyMemberId}. Encontrado: {Found}",
                    id,
                    familyMember != null);

                return familyMember;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar integrante. ID: {FamilyMemberId}",
                    id);

                throw;
            }
        }

        public async Task AddAsync(FamilyMember familyMember)
        {
            _logger.LogInformation(
                "Iniciando cadastro de integrante da família.");

            try
            {
                ValidateName(familyMember.Name);

                familyMember.Email = await ValidateEmailAsync(
                    familyMember.Email);

                _logger.LogDebug(
                    "Entrando no repositório: cadastro de integrante.");

                await _familyMemberRepository.AddAsync(familyMember);

                _logger.LogInformation(
                    "Saída do repositório: integrante cadastrado com sucesso. ID: {FamilyMemberId}",
                    familyMember.Id);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Cadastro não realizado devido a dados inválidos.");

                throw;
            }
            catch (DuplicateEmailException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Cadastro não realizado: e-mail duplicado.");

                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao cadastrar integrante da família.");

                throw;
            }
        }

        public async Task UpdateAsync(FamilyMember familyMember)
        {
            _logger.LogInformation(
                "Iniciando atualização de integrante. ID: {FamilyMemberId}",
                familyMember.Id);

            try
            {
                ValidateName(familyMember.Name);

                familyMember.Email = await ValidateEmailAsync(
                    familyMember.Email,
                    familyMember.Id);

                _logger.LogDebug(
                    "Entrando no repositório: atualização de integrante {FamilyMemberId}.",
                    familyMember.Id);

                await _familyMemberRepository.UpdateAsync(familyMember);

                _logger.LogInformation(
                    "Saída do repositório: integrante atualizado com sucesso. ID: {FamilyMemberId}",
                    familyMember.Id);
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Atualização não realizada devido a dados inválidos. ID: {FamilyMemberId}",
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
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao atualizar integrante. ID: {FamilyMemberId}",
                    familyMember.Id);

                throw;
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            _logger.LogInformation(
                "Iniciando exclusão de integrante. ID: {FamilyMemberId}",
                id);

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta do integrante antes da exclusão. ID: {FamilyMemberId}",
                    id);

                var familyMember =
                    await _familyMemberRepository.GetByIdAsync(id);

                if (familyMember == null)
                {
                    _logger.LogWarning(
                        "Exclusão não realizada: integrante não encontrado. ID: {FamilyMemberId}",
                        id);

                    throw new KeyNotFoundException(
                        "Integrante não encontrado.");
                }

                _logger.LogDebug(
                    "Entrando no repositório: exclusão de integrante {FamilyMemberId}.",
                    id);

                await _familyMemberRepository.DeleteAsync(id);

                _logger.LogInformation(
                    "Saída do repositório: integrante excluído com sucesso. ID: {FamilyMemberId}",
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
                    "Erro inesperado ao excluir integrante. ID: {FamilyMemberId}",
                    id);

                throw;
            }
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "O nome é obrigatório.");
            }
        }

        private async Task<string> ValidateEmailAsync(
            string? email,
            Guid? currentMemberId = null)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException(
                    "O e-mail é obrigatório.");
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();

            const string emailPattern =
                @"^[A-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[A-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@[A-Z0-9](?:[A-Z0-9-]{0,61}[A-Z0-9])?(?:\.[A-Z0-9](?:[A-Z0-9-]{0,61}[A-Z0-9])?)+$";

            var atIndex = normalizedEmail.LastIndexOf('@');

            if (normalizedEmail.Length > 254 ||
                atIndex > 64 ||
                !Regex.IsMatch(
                    normalizedEmail,
                    emailPattern,
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            {
                throw new ArgumentException(
                    "O formato do e-mail é inválido.");
            }

            try
            {
                _logger.LogDebug(
                    "Entrando no repositório: consulta para verificar duplicidade de e-mail.");

                var existingMember =
                    await _familyMemberRepository.GetByEmailAsync(
                        normalizedEmail);

                _logger.LogDebug(
                    "Saída do repositório: consulta de duplicidade concluída. Encontrado: {Found}",
                    existingMember != null);

                if (existingMember != null &&
                    existingMember.Id != currentMemberId)
                {
                    _logger.LogWarning(
                        "Tentativa de cadastro ou atualização com e-mail já existente. ID atual: {FamilyMemberId}",
                        currentMemberId);

                    throw new DuplicateEmailException(
                        "Este e-mail já está cadastrado para outro integrante.");
                }

                return normalizedEmail;
            }
            catch (DuplicateEmailException)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao consultar e-mail no repositório durante a validação.");

                throw;
            }
        }
    }

    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string message) : base(message)
        {
        }
    }
}
