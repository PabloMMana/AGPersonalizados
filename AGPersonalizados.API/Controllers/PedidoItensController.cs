using AGPersonalizados.Application.Services;
using AGPersonalizados.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AGPersonalizados.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoItensController : ControllerBase
    {
        private readonly PedidoItensService _pedidoItensService;

        public PedidoItensController(PedidoItensService pedidoItensService)
        {
            _pedidoItensService = pedidoItensService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var pedidoItens = await _pedidoItensService.GetAllAsync();
            return Ok(pedidoItens);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var pedidoItens = await _pedidoItensService.GetItensByPedidoId(id);
            if (pedidoItens == null)
            {
                return NotFound("Item de pedido não encontrado.");
            }
            return Ok(pedidoItens);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PedidoItens pedidoItens)
        {
            try
            {
                await _pedidoItensService.AddAsync(pedidoItens);
                return CreatedAtAction(nameof(Get), new { id = pedidoItens.Id }, pedidoItens);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] PedidoItens pedidoItens)
        {
            if (id != pedidoItens.Id)
            {
                return BadRequest("O ID do item de pedido não corresponde ao ID na URL.");
            }

            try
            {
                await _pedidoItensService.UpdateAsync(pedidoItens);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var pedidoItens = await _pedidoItensService.GetByIdAsync(id);
            if (pedidoItens == null)
            {
                return NotFound("Item de pedido não encontrado.");
            }
            await _pedidoItensService.DeleteAsync(id);
            return NoContent();
        }
        [HttpPost("{id}/finalizar")]
        public async Task<IActionResult> FinalizarItem(int id)
        {
            try
            {
                var itemAtualizado = await _pedidoItensService.FinalizarItemAsync(id);
                return Ok(itemAtualizado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                // Erro de Negócio (ex: Estoque Insuficiente)
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Erro interno ao processar a finalização do item.");
            }
        }
    }
}