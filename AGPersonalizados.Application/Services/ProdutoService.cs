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
           
            var produtoExistente = await _produtoRepository.GetByNameAsync(produto.Nome);

            if (produtoExistente != null)
            {
               
                throw new InvalidOperationException($"O Produto com o nome '{produto.Nome}' já está cadastrado.");
            }

           
            if (produto.Estoque == null)
            {
               
                produto.Estoque = new Estoque 
                {
                    Quantidade = 0,
                    
                };
            }

            
            await _produtoRepository.AddAsync(produto);
        }

        public async Task UpdateProduto(Produto produto)
        {
           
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