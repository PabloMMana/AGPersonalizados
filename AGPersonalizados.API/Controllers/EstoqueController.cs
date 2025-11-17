using AGPersonalizados.Application.Services;
using AGPersonalizados.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
            if (!ModelState.IsValid)
            {
                // Retorna os detalhes exatos do erro de validação para o frontend
                return BadRequest(ModelState);
            }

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
           
            estoque.Id = id;

          
            var estoqueExistente = await _estoqueService.GetEstoqueById(id);
            if (estoqueExistente == null)
            {
                return NotFound("Estoque não encontrado para atualização.");
            }

          

            try
            {
               
                estoqueExistente.Quantidade = estoque.Quantidade;
                estoqueExistente.ProdutoId = estoque.ProdutoId;
                

                await _estoqueService.UpdateEstoque(estoqueExistente);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest("Erro ao atualizar estoque: " + ex.Message);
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