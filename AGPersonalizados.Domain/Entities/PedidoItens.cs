namespace AGPersonalizados.Domain.Entities
{
    public class PedidoItens
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public int ProdutoId { get; set; }
        public string Descricao { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public int Status { get; set; } 


        // Propriedades de navegação para EF Core
        //public Pedido Pedido { get; set; }
        //public Produto Produto { get; set; }
    }
}