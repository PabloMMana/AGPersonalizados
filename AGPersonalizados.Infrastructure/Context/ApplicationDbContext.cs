using AGPersonalizados.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AGPersonalizados.Infrastructure.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Login> Logins { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Estoque> Estoques { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Venda> Vendas { get; set; }
        public DbSet<PedidoItens> PedidoItens { get; set; }
        public DbSet<Compra> Compras { get; set; }
        public DbSet<Fornecedor> Fornecedores { get; set; }
        public DbSet<CompraItens> CompraItens { get; set; }

        public object Estoque { get; internal set; }
        //public object CompraItens { get; internal set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CompraItens>().ToTable("CompraItens");
            //Configurações de relacionamento
            //modelBuilder.Entity<Cliente>()
            //    .HasOne(c => c.Login)
            //    .WithMany()
            //    .HasForeignKey(c => c.LoginId);

            //modelBuilder.Entity<Produto>()
            //    .HasOne(p => p.Estoque)
            //    .WithOne(e => e.Produto)
            //    .HasForeignKey<Estoque>(e => e.ProdutoId);

            //modelBuilder.Entity<Pedido>()
            //    .HasOne(p => p.Cliente)
            //    .WithMany(c => c.Pedidos)
            //    .HasForeignKey(p => p.ClienteId);

            //modelBuilder.Entity<Venda>()
            //    .HasOne(v => v.Pedido)
            //    .WithMany(p => p.Itens)
            //    .HasForeignKey(v => v.PedidoId);

            //modelBuilder.Entity<Venda>()
            //    .HasOne(v => v.Produto)
            //    .WithMany(p => p.Vendas)
            //    .HasForeignKey(v => v.ProdutoId);
        }
    }
}