using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RM550241_Checkpoint.Models
{
    public class RM550241_Produto
    {
        [Key]
        public int ProdutoId { get; set; }
        public string? Nome { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }

        public int FornecedorId { get; set; }
        public RM550241_Fornecedor? Fornecedor { get; set; }
    }
}