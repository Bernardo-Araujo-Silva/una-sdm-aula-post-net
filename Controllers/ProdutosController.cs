using Microsoft.AspNetCore.Mvc;
using AulaMetodosHttp.Models;

namespace AulaMetodosHttp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>();

        // GET: api/produtos
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(produtos);
        }

        // GET: api/produtos/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound();

            return Ok(produto);
        }

        // POST: api/produtos
        [HttpPost]
        public IActionResult Post([FromBody] Produto produto)
        {
            produtos.Add(produto);
            return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);
        }

        // PUT: api/produtos/1
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Produto produtoAtualizado)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound();

            produtos.Remove(produto);
            produtos.Add(produtoAtualizado);

            return NoContent();
        }

        // DELETE: api/produtos/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound();

            produtos.Remove(produto);
            return NoContent();
        }
    }
}