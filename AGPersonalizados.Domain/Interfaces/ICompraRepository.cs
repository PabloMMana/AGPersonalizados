using AGPersonalizados.Domain.Entities;

namespace AGPersonalizados.Domain.Interfaces
{
    public  interface ICompraRepository
    {
        Task<Compra> GetByIdAsync(int id);
        Task<IEnumerable<Compra>> GetAllAsync();
        Task AddAsync(Compra compra);
        Task UpdateAsync(Compra compra);
        Task DeleteAsync(Compra compra);
    }
}
