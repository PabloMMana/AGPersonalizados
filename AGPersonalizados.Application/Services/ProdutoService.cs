using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;

namespace AGPersonalizados.Application.Services
{
    public class ProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task<IEnumerable<Produto>> GetAllProdutoss()
        {
            return await _produtoRepository.GetAllAsync();
        }

        public async Task<Produto> GetProdutoById(int id)
        {
            return await _produtoRepository.GetByIdAsync(id);
        }

        public async Task AddProduto(Produto produto)
        {
            // Lógica de negócio, validações, etc.
            await _produtoRepository.AddAsync(produto);
        }

        public async Task UpdateProduto(Produto produto)
        {
            // Lógica de negócio
            await _produtoRepository.UpdateAsync(produto);
        }

        public async Task DeleteProduto(int id)
        {
            var produto = await _produtoRepository.GetByIdAsync(id);
            if (produto != null)
            {
                await _produtoRepository.DeleteAsync(produto);
            }
        }
    }
}