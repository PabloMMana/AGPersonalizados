using AGPersonalizados.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AGPersonalizados.Domain.Interfaces
{
    public interface IPedidoItensRepository
    {
        Task<IEnumerable<PedidoItens>> GetAllAsync();
        Task<PedidoItens> GetByIdAsync(int id);
        Task AddAsync(PedidoItens pedidoItens);
        Task UpdateAsync(PedidoItens pedidoItens);
        Task DeleteAsync(int id);
        Task<IEnumerable<PedidoItens>> GetItensByPedidoIdAsync(int pedidoId);
       
    }
}