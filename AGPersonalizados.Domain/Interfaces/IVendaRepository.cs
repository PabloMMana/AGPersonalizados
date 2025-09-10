using AGPersonalizados.Domain.Entities;

namespace AGPersonalizados.Domain.Interfaces
{
    public interface IVendaRepository
    {
        Task<Venda> GetByIdAsync(int id);
        Task<IEnumerable<Venda>> GetAllAsync();
        Task AddAsync(Venda venda);
        Task UpdateAsync(Venda venda);
        Task DeleteAsync(Venda venda);
      
    }
}