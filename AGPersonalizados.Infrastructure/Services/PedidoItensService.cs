using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using AGPersonalizados.Infrastructure.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AGPersonalizados.Application.Services
{
    public class PedidoItensService
    {
        private readonly IPedidoItensRepository _pedidoItensRepository;
        // Campo privado para o Repositório de Estoque
        private readonly IEstoqueRepository _estoqueService;

        // 🛑 CORREÇÃO CRÍTICA: O construtor deve receber e inicializar o IEstoqueRepository.
        public PedidoItensService(
            IPedidoItensRepository pedidoItensRepository,
            IEstoqueRepository estoqueRepository // 1. Adicione o IEstoqueRepository ao construtor
        )
        {
            _pedidoItensRepository = pedidoItensRepository;
            _estoqueService = estoqueRepository; // 2. Inicialize o campo _estoqueService
        }

        public async Task<IEnumerable<PedidoItens>> GetAllAsync()
        {
            return await _pedidoItensRepository.GetAllAsync();
        }

        public async Task<PedidoItens> GetByIdAsync(int id)
        {
            return await _pedidoItensRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(PedidoItens pedidoItens)
        {
            await _pedidoItensRepository.AddAsync(pedidoItens);
        }

        public async Task UpdateAsync(PedidoItens pedidoItens)
        {
            await _pedidoItensRepository.UpdateAsync(pedidoItens);
        }

        public async Task DeleteAsync(int id)
        {
            await _pedidoItensRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<PedidoItens>> GetItensByPedidoId(int pedidoId)
        {
            return await _pedidoItensRepository.GetItensByPedidoIdAsync(pedidoId);
        }

        public async Task<PedidoItens> FinalizarItemAsync(int itemId)
        {
            var item = await _pedidoItensRepository.GetByIdAsync(itemId);

            if (item == null)
            {
                throw new KeyNotFoundException($"Item de Pedido com ID {itemId} não encontrado.");
            }

            if (item.Status == 1) // Exemplo: 1 = Finalizado
            {
                return item;
            }

            // 3. A chamada aqui agora é válida pois _estoqueService não é nulo.
            await _estoqueService.DarBaixaEstoqueAsync(item.ProdutoId, item.Quantidade);

            item.Status = 1;
            await _pedidoItensRepository.UpdateAsync(item);

            return item;
        }
    }
}