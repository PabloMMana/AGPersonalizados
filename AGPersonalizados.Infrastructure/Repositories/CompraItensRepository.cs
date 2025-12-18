using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using AGPersonalizados.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;


namespace AGPersonalizados.Infrastructure.Repositories
{
    public class CompraItensRepository : ICompraItensRepository
    {
        private readonly ApplicationDbContext _context;
       
        public CompraItensRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CompraItens>> GetAllAsync()
        {
            return await _context.CompraItens.ToListAsync();
        }

        public async Task<CompraItens> GetByIdAsync(int id)
        {
            return await _context.CompraItens.FirstOrDefaultAsync(pi => pi.Id == id);
        }

        public async Task AddAsync(CompraItens compraItens)
        {
            _context.CompraItens.Add(compraItens);
            await _context.SaveChangesAsync();
        }


        public async Task UpdateAsync(CompraItens compraItens)
        {
            _context.Entry(compraItens).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
                  

        public async Task DeleteAsync(int id)
        {
            var compraItens = await _context.CompraItens.FindAsync(id);
            if (compraItens != null)
            {
                _context.CompraItens.Remove(compraItens);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<IEnumerable<CompraItens>> GetItensByCompraIdAsync(int compraId)
        {
            return await _context.CompraItens

                .Where(pi => pi.CompraId == compraId)
                //.Include(pi => pi.Produto)                
                .ToListAsync();
        }
    }
}