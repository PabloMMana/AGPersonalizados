using AGPersonalizados.Domain.Entities;

namespace AGPersonalizados.Domain.Interfaces
{
    public interface IProdutoRepository
    {
        Task<Produto> GetByIdAsync(int id);
        Task<IEnumerable<Produto>> GetAllAsync();
        Task AddAsync(Produto produto);
        Task UpdateAsync(Produto produto);
        Task DeleteAsync(Produto produto);
        Task<Produto> GetByNameAsync(string nome);
    }
}