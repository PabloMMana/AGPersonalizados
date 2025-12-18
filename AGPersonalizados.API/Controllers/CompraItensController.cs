using AGPersonalizados.Application.Services;
using AGPersonalizados.Domain.Entities;
using Microsoft.AspNetCore.Mvc;


namespace AGPersonalizados.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompraItensController : Controller
    {
        private readonly CompraItensService _compraItensService;

        public CompraItensController(CompraItensService compraItensService)
        {
            _compraItensService = compraItensService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var compraItens = await _compraItensService.GetAllAsync();
            return Ok(compraItens);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var compraItens = await _compraItensService.GetItensByCompraId(id);
            if (compraItens == null)
            {
                return NotFound("Item de compra não encontrado.");
            }
            return Ok(compraItens);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CompraItens compraItens)
        {
            try
            {
                await _compraItensService.AddAsync(compraItens);
                return CreatedAtAction(nameof(Get), new { id = compraItens.Id }, compraItens);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CompraItens compraItens)
        {
            if (id != compraItens.Id)
            {
                return BadRequest("O ID do item de compra não corresponde ao ID na URL.");
            }

            try
            {
                await _compraItensService.UpdateAsync(compraItens);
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
            var compraItens = await _compraItensService.GetByIdAsync(id);
            if (compraItens == null)
            {
                return NotFound("Item de compra não encontrado.");
            }
            await _compraItensService.DeleteAsync(id);
            return NoContent();
        }
        [HttpPost("{id}/finalizar")]
        public async Task<IActionResult> FinalizarItem(int id)
        {
            try
            {
                var itemAtualizado = await _compraItensService.FinalizarItemAsync(id);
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
