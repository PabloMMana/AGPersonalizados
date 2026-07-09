using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Fornecedor = AGPersonalizados.Domain.Entities.Fornecedor;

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
      
    }
}