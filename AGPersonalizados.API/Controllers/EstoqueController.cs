using AGPersonalizados.Application.Services;
using AGPersonalizados.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AGPersonalizados.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstoqueController : ControllerBase
    {
        private readonly EstoqueService _estoqueService;

        public EstoqueController(EstoqueService estoqueService)
        {
            _estoqueService = estoqueService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var estoques = await _estoqueService.GetAllEstoques();
            return Ok(estoques);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var estoque = await _estoqueService.GetEstoqueById(id);
            if (estoque == null)
            {
                return NotFound("Estoque não encontrado.");
            }
            return Ok(estoque);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Estoque estoque)
        {
            try
            {
                await _estoqueService.AddEstoque(estoque);
                return CreatedAtAction(nameof(Get), new { id = estoque.Id }, estoque);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Estoque estoque)
        {
            if (id != estoque.ProdutoId)
            {
                return BadRequest("O ID do estoque não corresponde ao ID na URL.");
            }

            try
            {
                await _estoqueService.UpdateEstoque(estoque);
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
            var estoque = await _estoqueService.GetEstoqueById(id);
            if (estoque == null)
            {
                return NotFound("Estoque não encontrado.");
            }
            await _estoqueService.DeleteEstoque(id);
            return NoContent();
        }
    }
}