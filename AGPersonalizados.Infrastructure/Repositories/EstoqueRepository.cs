using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using AGPersonalizados.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AGPersonalizados.Infrastructure.Repositories
{
    public class EstoqueRepository : IEstoqueRepository
    {
        private readonly ApplicationDbContext _context;

        public EstoqueRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Estoque estoque)
        {
            await _context.Estoques.AddAsync(estoque);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Estoque estoque)
        {
            _context.Estoques.Remove(estoque);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Estoque>> GetAllAsync()
        {
            return await _context.Estoques.ToListAsync();
        }

        public async Task<Estoque> GetByIdAsync(int id)
        {
            return await _context.Estoques
                //.Include(e => e.ProdutoId )
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task UpdateAsync(Estoque estoque)
        {
            _context.Estoques.Update(estoque);
            await _context.SaveChangesAsync();
        }


    }
}