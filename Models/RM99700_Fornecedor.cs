using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CP1_FIAP.Models
{
    public class RM99700_Fornecedor
    {
        [Key]
        public int IdFornecedor { get; set; }
        public string NrCEP { get; set; }
        public string DsEndereco { get; set; }
        public string Estado { get; set; }
        public string Cidade { get; set; }
    }
}