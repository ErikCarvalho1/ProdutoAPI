using System.ComponentModel.DataAnnotations;

namespace ProdutoAPI.Models
{
    public class Produto
    {
        [Key] // chave primaria 
        public int Id { get; set; }
        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome não pode exceder 100 caracteres.")]
        public string Nome { get; set; }
        public decimal Preco  {get; set ; }
    }
   
}
