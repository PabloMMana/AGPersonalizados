using AGPersonalizados.Application.Services;
using AGPersonalizados.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AGPersonalizados.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompraController : ControllerBase
    {
        private readonly CompraService _compraService;

        public CompraController(CompraService compraService)
        {
            _compraService = compraService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var compra = await _compraService.GetAllCompras();
            return Ok(compra);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var compra = await _compraService.GetCompraById(id);
            if (compra == null)
            {
                return NotFound("Compra não encontrada.");
            }
            return Ok(compra);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Compra compra)
        {
            try
            {
                await _compraService.AddCompra(compra);
                return CreatedAtAction(nameof(Get), new { id =compra.Id }, compra);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody]Compra compra)
        {
            if (id != compra.Id)
            {
                return BadRequest("O ID da compra não corresponde ao ID na URL.");
            }

            try
            {
                await _compraService.UpdateCompra(compra);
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
            var compra = await _compraService.GetCompraById(id);
            if (compra == null)
            {
                return NotFound("Compra  não encontrada.");
            }
            await _compraService.DeleteCompra(id);
            return NoContent();
        }
        [HttpPost("{id}/finalizar")]
        public async Task<IActionResult> Finalizar(int id)
        {
            try
            {
                await _compraService.FinalizarCompraAsync(id);
                return Ok(new { message = "Compra finalizada com sucesso e estoque atualizado!" });
            }
            catch (Exception ex)
            {
                // O BadRequest retorna a mensagem de erro da validação (ex: itens pendentes)
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}