using AGPersonalizados.Domain.Entities;

namespace AGPersonalizados.Domain.Interfaces
{
    public interface IEstoqueRepository
    {
        Task<Estoque> GetByIdAsync(int id);
        Task<IEnumerable<Estoque>> GetAllAsync();
        Task AddAsync(Estoque estoque);
        Task UpdateAsync(Estoque estoque);
        Task DeleteAsync(Estoque estoque);
        Task DarBaixaEstoqueAsync(int produtoId, int quantidade);
        Task<Estoque> GetByProdutoIdAsync(int produtoId);
        Task AtualizaEstoqueAsync(int produtoId, int quantidade);
    }
}