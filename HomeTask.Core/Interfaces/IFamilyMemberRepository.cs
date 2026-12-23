using HomeTask.Core.Domain.Entities;

namespace HomeTask.HomeTask.Core.Interfaces
{
    public interface IFamilyMemberRepository
    {
        Task<IEnumerable<FamilyMember>> GetAllAsync();

        Task<FamilyMember?> GetByIdAsync(Guid id);

        Task<FamilyMember?> GetByNameAsync(string name);

        Task<FamilyMember?> GetByEmailAsync(string email);

        Task<FamilyMember?> GetByWhatsappAsync(string whatsapp);

        Task AddAsync(FamilyMember familyMember);

        Task UpdateAsync(FamilyMember familyMember);

        Task DeleteAsync(Guid id);

        Task<(IEnumerable<FamilyMember> Data, int TotalRecords)>
            GetPagedAsync(
                int page,
                int pageSize,
                string sortBy,
                string sortDirection,
                string? filter);


    }
}
