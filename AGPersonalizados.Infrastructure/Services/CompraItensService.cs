using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using AGPersonalizados.Infrastructure.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AGPersonalizados.Application.Services
{
    public class CompraItensService
    {
        private readonly ICompraItensRepository _compraItensRepository;
        // Campo privado para o Repositório de Estoque
        private readonly IEstoqueRepository _estoqueService;

        // 🛑 CORREÇÃO CRÍTICA: O construtor deve receber e inicializar o IEstoqueRepository.
        public CompraItensService(
            ICompraItensRepository compraItensRepository,
            IEstoqueRepository estoqueRepository // 1. Adicione o IEstoqueRepository ao construtor
        )
        {
            _compraItensRepository = compraItensRepository;
            _estoqueService = estoqueRepository; // 2. Inicialize o campo _estoqueService
        }

        public async Task<IEnumerable<CompraItens>> GetAllAsync()
        {
            return await _compraItensRepository.GetAllAsync();
        }

        public async Task<CompraItens> GetByIdAsync(int id)
        {
            return await _compraItensRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(CompraItens compraItens)
        {
            await _compraItensRepository.AddAsync(compraItens);
        }

        public async Task UpdateAsync(CompraItens compraItens)
        {
            await _compraItensRepository.UpdateAsync(compraItens);
        }

        public async Task DeleteAsync(int id)
        {
            await _compraItensRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<CompraItens>> GetItensByCompraId(int compraId)
        {
            return await _compraItensRepository.GetItensByCompraIdAsync(compraId);
        }

        public async Task<CompraItens> FinalizarItemAsync(int itemId)
        {
            var item = await _compraItensRepository.GetByIdAsync(itemId);

            if (item == null)
            {
                throw new KeyNotFoundException($"Item de Compra com ID {itemId} não encontrado.");
            }

            if (item.Status == 1) // Exemplo: 1 = Finalizado
            {
                return item;
            }

            // 3. A chamada aqui agora é válida pois _estoqueService não é nulo.
            await _estoqueService.DarBaixaEstoqueAsync(item.ProdutoId, item.Quantidade);

            item.Status = 1;
            await _compraItensRepository.UpdateAsync(item);

            return item;
        }
    }
}