using CheckpointData.Models;
using Microsoft.EntityFrameworkCore;

namespace CheckpointData
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {

        public DbSet<RM98118_Fornecedor> RM98118_Fornecedores { get; set; }
        public DbSet<RM98118_Produto> RM98118_Produtos { get; set; }
        public DbSet<RM98118_Pedido> RM98118_Pedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurações para Fornecedor
            modelBuilder.Entity<RM98118_Fornecedor>(entity =>
            {
                entity.HasKey(e => e.idFornecedor);
                entity.Property(e => e.nrCEP).IsRequired().HasMaxLength(8);
                entity.Property(e => e.dsEndereco).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Estado).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Cidade).IsRequired().HasMaxLength(100);
            });

            // Configurações para Produto
            modelBuilder.Entity<RM98118_Produto>(entity =>
            {
                entity.HasKey(e => e.idProduto);
                entity.Property(e => e.nmProduto).IsRequired().HasMaxLength(100);
                entity.Property(e => e.preco).HasColumnType("decimal(18,2)");
            });

            // Configurações para Pedido
            modelBuilder.Entity<RM98118_Pedido>(entity =>
            {
                entity.HasKey(e => e.idPedido);
                entity.Property(e => e.dataPedido).IsRequired();
                entity.Property(e => e.valorTotal).HasColumnType("decimal(18,2)");
            });
        }
    }
}