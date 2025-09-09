using System.ComponentModel.DataAnnotations;

namespace RM550241_Checkpoint.Models
{
    public class RM550241_Fornecedor
    {
        [Key]
        public int idFornecedor { get; set; }
        public string? nrCEP { get; set; }
        public string? dsEndereco { get; set; }
        public string? Estado { get; set; }
        public string? Cidade { get; set; }

        public ICollection<RM550241_Produto>? Produtos { get; set; }
    }
}