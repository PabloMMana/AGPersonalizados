namespace AGPersonalizados.Domain.Entities
{
    public class Pedido
    {
        public int Id { get; set; }
        public DateTime DataPedido { get; set; }
        public int ClienteId { get; set; }
        public int Produto {  get; set; }
        public string NomeProduto { get; set; }
        public string Detalhes { get; set; }
        public float Quantidade { get; set; }        
        public int ValorTotal { get; set; }
        public int Status { get; set; }

        //public object PedidoItens { get; set; }
        //public Cliente Cliente { get; set; }
        //public ICollection<Venda> Itens { get; set; } = new List<Venda>();
        //public ICollection<PedidoItens> PedidoItens { get; set; }
        //public ICollection<PedidoItens> ProdutoId { get; set; }
    }
}