using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CP1_FIAP.Models
{
    public class RM99700_Pedido
    {
        [Key]
        public int IdPedido { get; set; }

        [Required]
        public DateTime DataPedido { get; set; }

        [Column(TypeName = "NUMBER(100,100)")] 
        public decimal ValorTotal { get; set; }
    }
}
