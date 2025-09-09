using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RM550241_Checkpoint.Models
{
    public class RM550241_Pedido
    {
        [Key]
        public int idPedido { get; set; }
        public DateTime dataPedido { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal valorTotal { get; set; }
    }
}