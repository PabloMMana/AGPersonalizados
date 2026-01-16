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
            
            await _compraRepository.AddAsync(compra);
        }

        public async Task UpdateCompra(Compra compra)
        {
            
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
        public async Task FinalizarCompraAsync(int id)
        {
            var compra = await _compraRepository.GetByIdAsync(id);

            if (compra == null) throw new Exception("Compra não encontrada.");

           
            if (compra.Itens == null || !compra.Itens.Any())
                throw new Exception("Não é possível finalizar uma compra sem itens.");

            if (compra.Itens.Any(item => item.Status != 1))
                throw new Exception("Existem itens pendentes. Finalize todos os itens antes de concluir a compra.");
                        
            compra.Status = 1;

            await _compraRepository.UpdateAsync(compra);
        }
    }
}