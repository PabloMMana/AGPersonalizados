using AGPersonalizados.Application.Services;
using AGPersonalizados.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AGPersonalizados.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly ProdutoService _produtoService;

        public ProdutoController(ProdutoService produtoService)
        {
            _produtoService = produtoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var produtos = await _produtoService.GetAllProdutoss();
            return Ok(produtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var produto = await _produtoService.GetProdutoById(id);
            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }
            return Ok(produto);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Produto produto)
        {
            try
            {
                await _produtoService.AddProduto(produto);
                return CreatedAtAction(nameof(Get), new { id = produto.Id }, produto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Produto produto)
        {
            if (id != produto.Id)
            {
                return BadRequest("O ID do produto não corresponde ao ID na URL.");
            }

            try
            {
                await _produtoService.UpdateProduto(produto);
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
           var produto = await _produtoService.GetProdutoById(id);
            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }
            await _produtoService.DeleteProduto(id);
            return NoContent();
        }
    }
}