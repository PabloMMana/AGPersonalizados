using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using AGPersonalizados.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AGPersonalizados.Infrastructure.Repositories
{
    public class PedidoItensRepository : IPedidoItensRepository
    {
        private readonly ApplicationDbContext _context;

        public PedidoItensRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PedidoItens>> GetAllAsync()
        {
            return await _context.PedidoItens.ToListAsync();
        }

        public async Task<PedidoItens> GetByIdAsync(int id)
        {
            return await _context.PedidoItens.FirstOrDefaultAsync(pi => pi.PedidoId == id);
        }

        public async Task AddAsync(PedidoItens pedidoItens)
        {
            _context.PedidoItens.Add(pedidoItens);
            await _context.SaveChangesAsync();
        }


        public async Task UpdateAsync(PedidoItens pedidoItens)
        {
            _context.Entry(pedidoItens).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var pedidoItens = await _context.PedidoItens.FindAsync(id);
            if (pedidoItens != null)
            {
                _context.PedidoItens.Remove(pedidoItens);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<IEnumerable<PedidoItens>> GetItensByPedidoIdAsync(int pedidoId)
        {
            return await _context.PedidoItens
                .Where(pi => pi.PedidoId == pedidoId)               
                .Include(pi => pi.Produto)                
                .ToListAsync();
        }
    }
}