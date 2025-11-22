using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProdutoAPI.Data;
using ProdutoAPI.Models;

namespace ProdutoAPI.Repository
{
    public class ProdutoRepository
    {
       private readonly ProdutoDbContext _context;
        public ProdutoRepository( ProdutoDbContext context)
        {
            _context = context;

        }
        public void criar(Produto produto)
        {
            _context.Produto.Add(produto);
            _context.SaveChanges();
        }

        public Produto ListarPorId(int Id)
        {
                                
          var produto =       _context.Produto.Find(Id);
            return produto;
  
        }
        public List<Produto> listar()
        {
           return _context.Produto.ToList();
        }

        public void Deletar(int id)
        {
            var produto = _context.Produto.Find(id);
            _context.Produto.Remove( produto);
            _context.SaveChanges();

        }
    }
}
