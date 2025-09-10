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
        public decimal Subtotal { get; set; }
    }
}