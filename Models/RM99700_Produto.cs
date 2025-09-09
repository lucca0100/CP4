using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CP1_FIAP.Models
{
    public class RM99700_Produto
    {
        [Key]
        public int IdProduto { get; set; }

        [Required]
        [MaxLength(200)] 
        public string NmProduto { get; set; }

        [Column(TypeName = "NUMBER(100,100)")] 
        public decimal Preco { get; set; }
    }
}
