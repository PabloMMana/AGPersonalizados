using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using AGPersonalizados.Infrastructure.Repositories;

namespace AGPersonalizados.Application.Services
{
    public class PedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IProdutoRepository _produtoRepository;
        private readonly IPedidoItensRepository _pedidoItensRepository; 
        private readonly IVendaRepository _vendaRepository; 
        private readonly IPedidoItensRepository? pedidoItensRepository;
        private readonly IVendaRepository? vendaRepository;

        public PedidoService(IPedidoRepository pedidoRepository, IPedidoItensRepository pedidoItensRepository, IVendaRepository vendaRepository)
        {
            _pedidoRepository = pedidoRepository;
            _pedidoItensRepository = pedidoItensRepository;
            _vendaRepository = vendaRepository;
        }


        public async Task<IEnumerable<Pedido>> GetAllPedidos()
        {
            return await _pedidoRepository.GetAllAsync();
        }
               

        public async Task AddPedido(Pedido pedido)
        {
            
            await _pedidoRepository.AddAsync(pedido);
        }

        public async Task UpdatePedido(Pedido pedido)
        {
           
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
        public async Task FinalizarPedidoEGerarVendaAsync(int pedidoId)
        {
            var pedido = await _pedidoRepository.GetByIdAsync(pedidoId);
           
            if (pedido == null)
            {
                throw new KeyNotFoundException($"Pedido com ID {pedidoId} não encontrado.");
            }

            if (pedido.Status == 1)
            {
                throw new InvalidOperationException("Este pedido já foi finalizado e a venda já foi registrada.");
            }

          
            var itens = await _pedidoItensRepository.GetItensByPedidoIdAsync(pedidoId);
            var itensDoPedido = await _pedidoItensRepository.GetItensByPedidoIdAsync(pedidoId);
            

            decimal valorTotalVenda = itensDoPedido.Sum(i => i.Quantidade * i.PrecoUnitario);
            decimal subTotal = itensDoPedido.Sum(i => i.Quantidade * i.PrecoUnitario);
            int quantidadeTotal = itensDoPedido.Sum(i => i.Quantidade);            
            pedido.Status = 1;

            if (itens.Any(i => i.Status != 1))
            {
                
                throw new InvalidOperationException("Não é possível finalizar o pedido. Há itens pendentes de finalização (baixa de estoque).");
            }

            
            var venda = new Venda
            {
                PedidoId = pedido.Id,
                DataVenda = DateTime.Now,
                PrecoUnitario = valorTotalVenda,
                ValorTotal = valorTotalVenda,
                ClienteId = pedido.ClienteId,
                Quantidade = quantidadeTotal,
                SubTotal = subTotal,
                Status =pedido.Status,
              
            };
            pedido.Status = 1;
            await _pedidoRepository.UpdateAsync(pedido);
            await _vendaRepository.AddAsync(venda);         
           
            
        }
    }
}
      
   