using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Interfaces;
using System.Text.RegularExpressions;

namespace HomeTask.HomeTask.Core.Services
{
    public class FamilyMemberService
    {
        private readonly IFamilyMemberRepository _familyMemberRepository;

        public FamilyMemberService(
            IFamilyMemberRepository familyMemberRepository)
        {
            _familyMemberRepository = familyMemberRepository;
        }

        public async Task<IEnumerable<FamilyMember>> GetAllAsync()
        {
            return await _familyMemberRepository.GetAllAsync();
        }

        public async Task<FamilyMember?> GetByIdAsync(Guid id)
        {
            return await _familyMemberRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(FamilyMember familyMember)
        {
            ValidateName(familyMember.Name);

            familyMember.Email = await ValidateEmailAsync(
                familyMember.Email
            );

            await _familyMemberRepository.AddAsync(familyMember);
        }

        public async Task UpdateAsync(FamilyMember familyMember)
        {
            ValidateName(familyMember.Name);

            familyMember.Email = await ValidateEmailAsync(
                familyMember.Email,
                familyMember.Id
            );

            await _familyMemberRepository.UpdateAsync(familyMember);
        }

        public async Task DeleteAsync(Guid id)
        {
            var familyMember = await _familyMemberRepository.GetByIdAsync(id);

            if (familyMember == null)
                throw new KeyNotFoundException("Integrante não encontrado.");

            await _familyMemberRepository.DeleteAsync(id);
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("O nome é obrigatório.");
        }

        private async Task<string> ValidateEmailAsync(
            string? email,
            Guid? currentMemberId = null)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("O e-mail é obrigatório.");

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
                throw new ArgumentException("O formato do e-mail é inválido.");
            }

            var existingMember =
                await _familyMemberRepository.GetByEmailAsync(normalizedEmail);

            if (existingMember != null &&
                existingMember.Id != currentMemberId)
            {
                throw new DuplicateEmailException(
                    "Este e-mail já está cadastrado para outro integrante."
                );
            }

            return normalizedEmail;
        }
    }

    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string message) : base(message)
        {
        }
    }
}
