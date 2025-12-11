using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;

namespace AGPersonalizados.Application.Services
{
    public class CompraService
    {
        private readonly ICompraRepository _compraRepository;

        public CompraService(ICompraRepository CompraRepository)
        {
            _compraRepository = CompraRepository;
        }

        public async Task<IEnumerable<Compra>> GetAllCompras()
        {
            return await _compraRepository.GetAllAsync();
        }

        public async Task<Compra> GetCompraById(int id)
        {
            return await _compraRepository.GetByIdAsync(id);
        }

        public async Task AddCompra(Compra compra)
        {
            // Lógica de negócio, validações, etc.
            await _compraRepository.AddAsync(compra);
        }

        public async Task UpdateCompra(Compra compra)
        {
            // Lógica de negócio
            await _compraRepository.UpdateAsync(compra);
        }

        public async Task DeleteCompra(int id)
        {
            var compra = await _compraRepository.GetByIdAsync(id);
            if (compra != null)
            {
                await _compraRepository.DeleteAsync(compra);
            }
        }
    }
}