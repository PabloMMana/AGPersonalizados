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
    }
}