using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;

namespace AGPersonalizados.Application.Services
{
    public class VendaService
    {
        private readonly IVendaRepository _vendaRepository;

        public VendaService(IVendaRepository vendaRepository)
        {
            _vendaRepository = vendaRepository;
        }

        public async Task<IEnumerable<Venda>> GetAllProdutoss()
        {
            return await _vendaRepository.GetAllAsync();
        }

        public async Task<Venda> GetVendaById(int id)
        {
            return await _vendaRepository.GetByIdAsync(id);
        }

        public async Task AddVenda(Venda venda)
        {
            // Lógica de negócio, validações, etc.
            await _vendaRepository.AddAsync(venda);
        }

        public async Task UpdateVenda(Venda venda)
        {
            // Lógica de negócio
            await _vendaRepository.UpdateAsync(venda);
        }

        public async Task DeleteVenda(int id)
        {
            var venda = await _vendaRepository.GetByIdAsync(id);
            if (venda != null)
            {
                await _vendaRepository.DeleteAsync(venda);
            }
        }
    }
}