
namespace AGPersonalizados.Domain.Entities
{
    public class Venda
    {
        public int Id { get; set; }

        public int PedidoId { get; set; }
        //public Pedido Pedido { get; set; }
        public int ProdutoId { get; set; }
        //public Produto Produto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        
        public decimal SubTotal { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal ValorTotal { get; set; }
        public int ClienteId { get; set; }
    }
}