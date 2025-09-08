using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CP1_FIAP.Models
{
    public class RM99526_Fornecedor
    {
        [Key]
        public int idFornecedor { get; set; }
        public string nrCEP { get; set; }
        public string dsEndereco { get; set; }
        public string Estado { get; set; }
        public string Cidade { get; set; }
    }
}