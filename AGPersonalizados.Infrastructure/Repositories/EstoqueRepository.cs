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
        public async Task DarBaixaEstoqueAsync(int produtoId, int quantidade)
        {
            // 1. Busca o estoque usando o novo método GetByProdutoIdAsync
            var estoque = await GetByProdutoIdAsync(produtoId);

            if (estoque == null)
            {
                throw new InvalidOperationException($"Estoque não encontrado para o Produto ID: {produtoId}");
            }

            // NOTA: A validação de estoque suficiente (if (estoque.Quantidade < quantidade))
            // deve ser movida para o EstoqueService para seguir o padrão da Service Layer.

            // 1. Aplica a baixa
            estoque.Quantidade -= quantidade;

            // 2. Persiste a mudança, usando a coleção correta no DbContext
            _context.Estoques.Update(estoque); // 🛑 CORRIGIDO: de 'Estoque' para 'Estoques'
            await _context.SaveChangesAsync();
        }

        public async Task AtualizaEstoqueAsync(int produtoId, int quantidade)
        {
            // 1. Busca o estoque usando o novo método GetByProdutoIdAsync
            var estoque = await GetByProdutoIdAsync(produtoId);

            if (estoque == null)
            {
                throw new InvalidOperationException($"Estoque não encontrado para o Produto ID: {produtoId}");
            }

            // NOTA: A validação de estoque suficiente (if (estoque.Quantidade < quantidade))
            // deve ser movida para o EstoqueService para seguir o padrão da Service Layer.

            // 1. Aplica a baixa
            estoque.Quantidade += quantidade;

            // 2. Persiste a mudança, usando a coleção correta no DbContext
            _context.Estoques.Update(estoque); // 🛑 CORRIGIDO: de 'Estoque' para 'Estoques'
            await _context.SaveChangesAsync();
        }

        public async Task<Estoque> GetByProdutoIdAsync(int produtoId)
        {
            // Usa a coleção Estoques do seu DbContext para encontrar o registro
            return await _context.Estoques
                                 .FirstOrDefaultAsync(e => e.ProdutoId == produtoId);
        }

    }
}