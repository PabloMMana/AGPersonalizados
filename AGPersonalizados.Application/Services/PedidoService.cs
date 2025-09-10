using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using AGPersonalizados.Infrastructure.Repositories;

namespace AGPersonalizados.Application.Services
{
    public class PedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IProdutoRepository _produtoRepository;
      

        public PedidoService(IPedidoRepository pedidoRepository)
        {
            _pedidoRepository = pedidoRepository;
            //_pedidoItensRepository = pedidoItensRepository;
        }


        public async Task<IEnumerable<Pedido>> GetAllPedidos()
        {
            return await _pedidoRepository.GetAllAsync();
        }
               

        public async Task AddPedido(Pedido pedido)
        {
            // Lógica de negócio, validações, etc.
            await _pedidoRepository.AddAsync(pedido);
        }

        public async Task UpdatePedido(Pedido pedido)
        {
            // Lógica de negócio
            await _pedidoRepository.UpdateAsync(pedido);
        }

        public async Task<Pedido> GetByIdAsync(int id)
        {
            return await _pedidoRepository.GetByIdAsync(id);
        }

        public async Task DeletePedidoAsync(int id)
        {
            await _pedidoRepository.DeleteAsync(id);
        }
      
    }
}