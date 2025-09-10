using AGPersonalizados.Application.Services;
using AGPersonalizados.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AGPersonalizados.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendaController : ControllerBase
    {
        private readonly VendaService _vendaService;

        public VendaController(VendaService vendaService)
        {
            _vendaService = vendaService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var vendas = await _vendaService.GetAllProdutoss();
            return Ok(vendas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var venda = await _vendaService.GetVendaById(id);
            if (venda == null)
            {
                return NotFound("Venda não encontrada.");
            }
            return Ok(venda);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Venda venda)
        {
            try
            {
                await _vendaService.AddVenda(venda);
                return CreatedAtAction(nameof(Get), new { id = venda.Id }, venda);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Venda venda)
        {
            if (id != venda.Id)
            {
                return BadRequest("O ID da venda não corresponde ao ID na URL.");
            }

            try
            {
                await _vendaService.UpdateVenda(venda);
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
            var venda = await _vendaService.GetVendaById(id);
            if (venda == null)
            {
                return NotFound("Venda não encontrada.");
            }
            await _vendaService.DeleteVenda(id);
            return NoContent();
        }
    }
}