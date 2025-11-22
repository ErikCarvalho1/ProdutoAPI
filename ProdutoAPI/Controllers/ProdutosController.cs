using Microsoft.AspNetCore.Mvc;
using NuGet.Versioning;
using ProdutoAPI.Models;
using ProdutoAPI.Repository;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ProdutoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly ProdutoRepository _produtoRepository;
        public ProdutosController(ProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
            
        }
        // GET: api/<ProdutosController>
        [HttpGet]
        public List<Produto> Get()
        {
            return _produtoRepository.listar(); 
        
        }



        // GET api/<ProdutosController>/5
        [HttpGet("{id}")]
        public Produto Get(int id)
        {
           return _produtoRepository.ListarPorId(id);
           
        }


        
        // POST api/<ProdutosController>
        [HttpPost]
        public ActionResult Post([FromBody] Produto produto)
        {
            _produtoRepository.criar(produto);
            return Ok("Produto cadastrado");

        }

        // PUT api/<ProdutosController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ProdutosController>/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _produtoRepository.Deletar(id);
            return NoContent();
        }
    }
}
