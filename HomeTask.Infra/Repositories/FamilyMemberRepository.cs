using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Interfaces;
using HomeTask.HomeTask.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace HomeTask.HomeTask.Infra.Repositories
{
    public class FamilyMemberRepository : IFamilyMemberRepository
    {
        private readonly HomeTaskDbContext _context;

        public FamilyMemberRepository(HomeTaskDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FamilyMember>> GetAllAsync()
        {
            return await _context.FamilyMembers.ToListAsync();
        }

        public async Task<FamilyMember?> GetByIdAsync(Guid id)
        {
            return await _context.FamilyMembers
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<FamilyMember?> GetByEmailAsync(string email)
        {
            return await _context.FamilyMembers
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task AddAsync(FamilyMember familyMember)
        {
            await _context.FamilyMembers.AddAsync(familyMember);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(FamilyMember familyMember)
        {
            var existingMember = await _context.FamilyMembers
                .FirstOrDefaultAsync(x => x.Id == familyMember.Id);

            if (existingMember != null)
            {
                existingMember.Name = familyMember.Name;
                existingMember.Email = familyMember.Email;
                existingMember.IsActive = familyMember.IsActive;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var familyMember = await _context.FamilyMembers
                .FirstOrDefaultAsync(x => x.Id == id);

            if (familyMember != null)
            {
                _context.FamilyMembers.Remove(familyMember);
                await _context.SaveChangesAsync();
            }
        }
    }
}