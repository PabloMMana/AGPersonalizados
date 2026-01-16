using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using AGPersonalizados.Infrastructure.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AGPersonalizados.Application.Services
{
    public class CompraItensService
    {
        private readonly ICompraItensRepository _compraItensRepository;
        private readonly IEstoqueRepository _estoqueService;

        
        public CompraItensService(
            ICompraItensRepository compraItensRepository,
            IEstoqueRepository estoqueRepository 
        )
        {
            _compraItensRepository = compraItensRepository;
            _estoqueService = estoqueRepository; 
        }

        public async Task<IEnumerable<CompraItens>> GetAllAsync()
        {
            return await _compraItensRepository.GetAllAsync();
        }

        public async Task<CompraItens> GetByIdAsync(int id)
        {
            return await _compraItensRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(CompraItens compraItens)
        {
            await _compraItensRepository.AddAsync(compraItens);
        }

        public async Task UpdateAsync(CompraItens compraItens)
        {
            await _compraItensRepository.UpdateAsync(compraItens);
        }

        public async Task DeleteAsync(int id)
        {
            await _compraItensRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<CompraItens>> GetItensByCompraId(int compraId)
        {
            return await _compraItensRepository.GetItensByCompraIdAsync(compraId);
        }

        public async Task<CompraItens> FinalizarItemAsync(int itemId)
        {
            var item = await _compraItensRepository.GetByIdAsync(itemId);

            if (item == null)
            {
                throw new KeyNotFoundException($"Item de Compra com ID {itemId} não encontrado.");
            }

            if (item.Status == 1) 
            {
                return item;
            }

            
            await _estoqueService.AtualizaEstoqueAsync(item.ProdutoId, item.Quantidade);

            item.Status = 1;
            await _compraItensRepository.UpdateAsync(item);

            return item;
        }
    }
}