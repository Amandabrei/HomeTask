using HomeTask.Core.Domain.Entities;

namespace HomeTask.HomeTask.Core.Interfaces
{
    public interface IFamilyMemberRepository
    {
        Task<IEnumerable<FamilyMember>> GetAllAsync();

        Task<FamilyMember?> GetByIdAsync(Guid id);

        Task<FamilyMember?> GetByEmailAsync(string email);

        Task AddAsync(FamilyMember familyMember);

        Task UpdateAsync(FamilyMember familyMember);

        Task DeleteAsync(Guid id);
    }
}
