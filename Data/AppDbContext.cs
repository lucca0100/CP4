using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CP1_FIAP.Models;

namespace CP1_FIAP.Data
{
    public class AppDbContext : DbContext


    {
        public DbSet<RM99526_Fornecedor> Fornecedores { get; set; }
        public DbSet<RM99526_Produto> Produtos { get; set; }
        public DbSet<RM99526_Pedido> Pedidos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=CP1_FIAP;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
