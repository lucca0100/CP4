using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CP1_FIAP.Models
{
    public class RM99526_Pedido
    {
        [Key]
        public int idPedido { get; set; }
        public DateTime dataPedido { get; set; }
        public decimal valorTotal { get; set; }
    }
}