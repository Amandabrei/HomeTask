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

        public async Task<(IEnumerable<FamilyMember> Data, int TotalRecords)>
            GetPagedAsync(
                int page,
                int pageSize,
                string sortBy,
                string sortDirection,
                string? filter)
        {
            var query = _context.FamilyMembers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter))
            {
                query = query.Where(member =>
                    EF.Functions.Like(member.Name, $"%{filter.Trim()}%"));
            }

            var descending = sortDirection.Equals(
                "desc",
                StringComparison.OrdinalIgnoreCase);

            query = sortBy.ToLowerInvariant() switch
            {
                "name" => descending
                    ? query.OrderByDescending(member => member.Name)
                    : query.OrderBy(member => member.Name),

                "email" => descending
                    ? query.OrderByDescending(member => member.Email)
                    : query.OrderBy(member => member.Email),

                "whatsapp" => descending
                    ? query.OrderByDescending(member => member.Whatsapp)
                    : query.OrderBy(member => member.Whatsapp),

                "createdat" => descending
                    ? query.OrderByDescending(member => member.CreatedAt)
                    : query.OrderBy(member => member.CreatedAt),

                "isactive" => descending
                    ? query.OrderByDescending(member => member.IsActive)
                    : query.OrderBy(member => member.IsActive),

                _ => query.OrderBy(member => member.Name)
            };

            var totalRecords = await query.CountAsync(); //aqui consulta todos os registros antes da pagincao

            var data = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalRecords);
        }


        public async Task<FamilyMember?> GetByIdAsync(Guid id)
        {
            return await _context.FamilyMembers
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<FamilyMember?> GetByNameAsync(string name)
        {
            var normalizedName = name.Trim().ToLower();

            return await _context.FamilyMembers
                .FirstOrDefaultAsync(x =>
                    x.Name.Trim().ToLower() == normalizedName);
        }

        public async Task<FamilyMember?> GetByEmailAsync(string email)
        {
            return await _context.FamilyMembers
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<FamilyMember?> GetByWhatsappAsync(string whatsapp)
        {
            return await _context.FamilyMembers
                .FirstOrDefaultAsync(x => x.Whatsapp == whatsapp);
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
                existingMember.Whatsapp = familyMember.Whatsapp;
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