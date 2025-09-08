using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CP1_FIAP.Models

{
    public class RM99526_Produto
    {
        [Key]
        public int idProduto { get; set; }
        public string nmProduto { get; set; }
        public decimal preco { get; set; }
    }
}