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
            // 1. VERIFICAR DUPLICIDADE
            // Verifique se já existe um produto com o mesmo nome (comparação sem distinguir maiúsculas/minúsculas)
            var produtoExistente = await _produtoRepository.GetByNameAsync(produto.Nome);

            if (produtoExistente != null)
            {
                // Se o produto já existe, lance uma exceção para o Controller capturar e retornar BadRequest
                throw new InvalidOperationException($"O Produto com o nome '{produto.Nome}' já está cadastrado.");
            }

            // 2. GARANTIR ENTRADA DE ESTOQUE (para resolver o erro de validação anterior: "Estoque field is required")
            // Nota: Embora 'Estoque' esteja comentado em Produto.cs, a validação no backend C# o exige,
            // então estamos assumindo que ele está presente, mas não foi fornecido pelo frontend.
            if (produto.Estoque == null)
            {
                // Cria o objeto Estoque com dados iniciais (Quantidade 0)
                produto.Estoque = new Estoque // Assumindo que a classe Estoque existe
                {
                    Quantidade = 0,
                    // Outras propriedades obrigatórias de Estoque, se houver
                };
            }

            // 3. CADASTRAR PRODUTO E O ESTOQUE RELACIONADO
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