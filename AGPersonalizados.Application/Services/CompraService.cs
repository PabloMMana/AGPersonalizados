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
        public async Task FinalizarCompraAsync(int id)
        {
            var compra = await _compraRepository.GetByIdAsync(id);

            if (compra == null) throw new Exception("Compra não encontrada.");

            // 1. Validação: Verifica se todos os itens estão com status 1
            if (compra.Itens == null || !compra.Itens.Any())
                throw new Exception("Não é possível finalizar uma compra sem itens.");

            if (compra.Itens.Any(item => item.Status != 1))
                throw new Exception("Existem itens pendentes. Finalize todos os itens antes de concluir a compra.");

            // 2. Regra de Negócio: Alterar status da compra para 1
            compra.Status = 1;

            // 3. Lógica de Estoque (Exemplo simplificado)
            // foreach(var item in compra.Itens) { 
            //    var produto = await _produtoRepo.GetById(item.ProdutoId);
            //    produto.Quantidade += item.Quantidade;
            // }

            await _compraRepository.UpdateAsync(compra);
        }
    }
}