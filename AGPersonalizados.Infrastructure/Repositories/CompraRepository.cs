using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using AGPersonalizados.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AGPersonalizados.Infrastructure.Repositories
{
    public class CompraRepository : ICompraRepository
    {
        private readonly ApplicationDbContext _context;

        public CompraRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Compra compra)
        {
            await _context.Compras.AddAsync(compra);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Compra compra)
        {
            _context.Compras.Remove(compra);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Compra>> GetAllAsync()
        {
            return await _context.Compras.ToListAsync();
        }

        public async Task<Compra> GetByIdAsync(int id)
        {
            var compra = await _context.Compras.FindAsync(id);

            // Se o cliente não for encontrado, FindAsync retorna null
            return await _context.Compras
         .Include(c => c.Itens)
         .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task UpdateAsync(Compra compra)
        {
            _context.Compras.Update(compra);
            await _context.SaveChangesAsync();
        }
        
    }
}