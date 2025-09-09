using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CP1_FIAP.Models;

namespace CP1_FIAP.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)


    {

        public DbSet<RM99700_Fornecedor> Fornecedores { get; set; }
        public DbSet<RM99700_Produto> Produtos { get; set; }
        public DbSet<RM99700_Pedido> Pedidos { get; set; }

    }
}
