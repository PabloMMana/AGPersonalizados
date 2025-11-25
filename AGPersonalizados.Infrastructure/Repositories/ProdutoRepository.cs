using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using AGPersonalizados.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AGPersonalizados.Infrastructure.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly ApplicationDbContext _context;

        public ProdutoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Produto produto)
        {
            await _context.Produtos.AddAsync(produto);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Produto produto)
        {
            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Produto>> GetAllAsync()
        {
            return await _context.Produtos.ToListAsync();
        }

        public async Task<Produto> GetByIdAsync(int id)
        {
            return await _context.Produtos.FirstOrDefaultAsync(p => p.Id == id);
            
        }

        public async Task UpdateAsync(Produto produto)
        {
            _context.Produtos.Update(produto);
            await _context.SaveChangesAsync();
        }
        public async Task<Produto> GetByNameAsync(string nome)
        {
            // Usa SingleOrDefaultAsync para buscar o primeiro produto com o nome exato.
            // ToLower() ou ToUpper() garante a busca sem distinção de maiúsculas/minúsculas.
            return await _context.Produtos
                                 .Include(p => p.Estoque) // Opcional: Incluir o Estoque para o Service, se necessário
                                 .SingleOrDefaultAsync(p => p.Nome.ToLower() == nome.ToLower());
        }
    }
}