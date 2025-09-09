using Microsoft.EntityFrameworkCore;
using RM550241_Checkpoint.Models;

namespace RM550241_Checkpoint.Data
{
    public class RM550241_Context : DbContext
    {
        public DbSet<RM550241_Produto> Produtos { get; set; }
        public DbSet<RM550241_Fornecedor> Fornecedores { get; set; }
        public DbSet<RM550241_Pedido> Pedidos { get; set; }

        public RM550241_Context(DbContextOptions<RM550241_Context> options) : base(options) { }
        public RM550241_Context() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Checkpoint;Integrated Security=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RM550241_Fornecedor>().ToTable("RM550241_Fornecedor");
            modelBuilder.Entity<RM550241_Produto>().ToTable("RM550241_Produto");
            modelBuilder.Entity<RM550241_Pedido>().ToTable("RM550241_Pedido");
        }
    }
}