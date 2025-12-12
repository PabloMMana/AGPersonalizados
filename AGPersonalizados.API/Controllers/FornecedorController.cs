using AGPersonalizados.Application.Services;
using AGPersonalizados.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGPersonalizados.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize] // Exige autenticação para todos os endpoints
    public class FornecedorController : ControllerBase
    {
        private readonly FornecedorService _fornecedorService;

        public FornecedorController(FornecedorService fornecedorService)
        {
            _fornecedorService = fornecedorService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var fornecedor = await _fornecedorService.GetAllFornecedor();
            return Ok(fornecedor);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var fornecedor = await _fornecedorService.GetFornecedorById(id);
            if (fornecedor == null)
            {
                return NotFound();
            }
            return Ok(fornecedor);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Fornecedor fornecedor)
        {
            await _fornecedorService.AddFornecedor(fornecedor);
            return CreatedAtAction(nameof(Get), new { id = fornecedor.Id }, fornecedor);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Fornecedor fornecedor)
        {
            if (id != fornecedor.Id)
            {
                return BadRequest();
            }
            await _fornecedorService.UpdateFornecedor(fornecedor);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _fornecedorService.DeleteFornecedor(id);
            return NoContent();
        }
    }
}