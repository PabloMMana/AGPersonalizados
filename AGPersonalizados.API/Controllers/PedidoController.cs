using AGPersonalizados.API.Models;
using AGPersonalizados.Application.Services;
using AGPersonalizados.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AGPersonalizados.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly PedidoService _pedidoService;

        public PedidoController(PedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var pedidos = await _pedidoService.GetAllPedidos();
            return Ok(pedidos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var pedido = await _pedidoService.GetByIdAsync(id);
            if (pedido == null)
            {
                return NotFound("Pedido não encontrado.");
            }
            return Ok(pedido);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Pedido pedido)
        {
            try
            {
                await _pedidoService.AddPedido(pedido);
                return CreatedAtAction(nameof(Get), new { id = pedido.Id }, pedido);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Pedido pedido)
        {
            if (id != pedido.Id)
            {
                return BadRequest("O ID do pedido não corresponde ao ID na URL.");
            }

            try
            {
                await _pedidoService.UpdatePedido(pedido);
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
            var pedido = await _pedidoService.GetByIdAsync(id);
            if (pedido == null)
            {
                return NotFound("Pedido não encontrado.");
            }
            await _pedidoService.DeletePedidoAsync(id);
            return NoContent();
        }
        [HttpPost("{id}/finalizar")] // Ex: POST /api/pedidos/10/finalizar
        public async Task<IActionResult> FinalizarPedido(int id)
        {
            try
            {

                await _pedidoService.FinalizarPedidoEGerarVendaAsync(id);

                return Ok(new { message = $"Pedido {id} finalizado e venda registrada com sucesso!" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Pedido com ID {id} não encontrado.");
            }
            catch (InvalidOperationException ex)
            {
                // 🛑 Retorna o erro de validação para o Front-end
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno ao finalizar pedido: {ex.Message}");
            }
        }


    }
}