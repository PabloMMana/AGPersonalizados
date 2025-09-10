using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;

namespace AGPersonalizados.Application.Services
{
    public class ClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<IEnumerable<Cliente>> GetAllClientes()
        {
            return await _clienteRepository.GetAllAsync();
        }

        public async Task<Cliente> GetClienteById(int id)
        {
            return await _clienteRepository.GetByIdAsync(id);
        }

        public async Task AddCliente(Cliente cliente)
        {
            // Lógica de negócio, validações, etc.
            await _clienteRepository.AddAsync(cliente);
        }

        public async Task UpdateCliente(Cliente cliente)
        {
            // Lógica de negócio
            await _clienteRepository.UpdateAsync(cliente);
        }

        public async Task DeleteCliente(int id)
        {
            var cliente = await _clienteRepository.GetByIdAsync(id);
            if (cliente != null)
            {
                await _clienteRepository.DeleteAsync(cliente);
            }
        }
    }
}