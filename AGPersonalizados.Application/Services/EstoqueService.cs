using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;

namespace AGPersonalizados.Application.Services
{
    public class EstoqueService
    {
        private readonly IEstoqueRepository _estoqueRepository;

        public EstoqueService(IEstoqueRepository estoqueRepository)
        {
            _estoqueRepository = estoqueRepository;
        }

        public async Task<IEnumerable<Estoque>> GetAllEstoques()
        {
            return await _estoqueRepository.GetAllAsync();
        }

        public async Task<Estoque> GetEstoqueById(int id)
        {
            return await _estoqueRepository.GetByIdAsync(id);
        }

        public async Task AddEstoque(Estoque estoque)
        {
            // Lógica de negócio, validações, etc.
            await _estoqueRepository.AddAsync(estoque);
        }

        public async Task UpdateEstoque(Estoque estoque)
        {
            // Lógica de negócio
            await _estoqueRepository.UpdateAsync(estoque);
        }

        public async Task DeleteEstoque(int id)
        {
            var estoque = await _estoqueRepository.GetByIdAsync(id);
            if (estoque != null)
            {
                await _estoqueRepository.DeleteAsync(estoque);
            }
        }
        public async Task DarBaixaEstoqueAsync(int produtoId, int quantidadeBaixa)
        {
            // 1. Obter o registro de Estoque pelo ProdutoId
            var estoque = await _estoqueRepository.GetByIdAsync(produtoId);

            if (estoque == null)
            {
                throw new InvalidOperationException($"Estoque não encontrado para o Produto ID: {produtoId}.");
            }

            // 2. Verificar se há estoque suficiente
            if (estoque.Quantidade < quantidadeBaixa)
            {
                throw new InvalidOperationException($"Estoque insuficiente! Apenas {estoque.Quantidade} em estoque para o Produto ID: {produtoId}.");
            }

            // 3. Realizar a baixa
            estoque.Quantidade -= quantidadeBaixa;

            // 4. Salvar a alteração no banco de dados
            await _estoqueRepository.UpdateAsync(estoque);
        }

    }
}