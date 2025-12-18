using AGPersonalizados.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace AGPersonalizados.Domain.Interfaces
{
    public interface ICompraItensRepository
    {
        Task<IEnumerable<CompraItens>> GetAllAsync();
        Task<CompraItens> GetByIdAsync(int id);
        Task AddAsync(CompraItens compraItens);
        Task UpdateAsync(CompraItens compraItens);
        Task DeleteAsync(int id);
        Task<IEnumerable<CompraItens>> GetItensByCompraIdAsync(int compraId);
    }
}
