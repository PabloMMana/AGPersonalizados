using AGPersonalizados.Domain.Entities;

namespace AGPersonalizados.Domain.Interfaces
{
    public interface ILoginRepository
    {
        Task<Login> GetByIdAsync(int email);
        Task<IEnumerable<Login>> GetAllAsync();
        Task AddAsync(Login login);
        Task UpdateAsync(Login login);
        Task DeleteAsync(Login login);
        Task<Login> GetByEmailAsync(string email);
    }
}