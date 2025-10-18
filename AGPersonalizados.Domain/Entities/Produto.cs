namespace AGPersonalizados.Domain.Entities
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal Preco { get; set; }
        //public Estoque Estoque { get; set; }
        //public ICollection<Venda> Vendas { get; set; } = new List<Venda>();
       // public ICollection<PedidoItens> PedidoItens { get; set; }
    }
}