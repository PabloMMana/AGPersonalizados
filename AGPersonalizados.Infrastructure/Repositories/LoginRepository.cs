using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using AGPersonalizados.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AGPersonalizados.Infrastructure.Repositories
{
    public class LoginRepository : ILoginRepository
    {
        private readonly ApplicationDbContext _context;

        public LoginRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Login login)
        {
            await _context.Logins.AddAsync(login);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Login login)
        {
            _context.Logins.Remove(login);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Login>> GetAllAsync()
        {
            return await _context.Logins.ToListAsync();
        }

        public async Task<Login> GetByIdAsync(int id)
        {
            return await _context.Logins
                .Include(l => l.Id)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task UpdateAsync(Login login)
        {
            _context.Logins.Update(login);
            await _context.SaveChangesAsync();
        }
        public async Task<Login> GetByEmailAsync(string email)
        {
            return await _context.Logins.FirstOrDefaultAsync(l => l.Email == email);
        }

       
    }
}