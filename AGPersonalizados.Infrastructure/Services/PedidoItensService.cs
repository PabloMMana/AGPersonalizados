using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AGPersonalizados.Application.Services
{
    public class PedidoItensService
    {
        private readonly IPedidoItensRepository _pedidoItensRepository;

        public PedidoItensService(IPedidoItensRepository pedidoItensRepository)
        {
            _pedidoItensRepository = pedidoItensRepository;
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
                // Já está finalizado, pode retornar sem processar o estoque novamente.
                return item;
            }

            item.Status = 1;

            // 3. Persistir a mudança no status
            await _pedidoItensRepository.UpdateAsync(item);

            return item;
        }
    }
}