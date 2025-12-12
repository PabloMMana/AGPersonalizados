using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;

namespace AGPersonalizados.Application.Services
{
    public class FornecedorService
    {
        private readonly IFornecedorRepository _fornecedorRepository;

        public FornecedorService(IFornecedorRepository FornecedorRepository)
        {
            _fornecedorRepository = FornecedorRepository;
        }

        public async Task<IEnumerable<Fornecedor>> GetAllFornecedor()
        {
            return await _fornecedorRepository.GetAllAsync();
        }

        public async Task<Fornecedor> GetFornecedorById(int id)
        {
            return await _fornecedorRepository.GetByIdAsync(id);
        }

        public async Task AddFornecedor(Fornecedor fornecedor)
        {
            // Lógica de negócio, validações, etc.
            await _fornecedorRepository.AddAsync(fornecedor);
        }

        public async Task UpdateFornecedor(Fornecedor fornecedor)
        {
            // Lógica de negócio
            await _fornecedorRepository.UpdateAsync(fornecedor);
        }

        public async Task DeleteFornecedor(int id)
        {
            var fornecedor = await _fornecedorRepository.GetByIdAsync(id);
            if (fornecedor != null)
            {
                await _fornecedorRepository.DeleteAsync(fornecedor);
            }
        }
    }
}