using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AGPersonalizados.Domain.Entities
{
    public class Compra
    {
        public int Id { get; set; }
        public DateTime DataCompra { get; set; }
        public int FornecedorId { get; set; } // Você precisará de uma entidade Fornecedor
        public string descricao { get; set; }
        public decimal ValorTotal { get; set; }
        public int Status { get; set; } // Ex: 0 = Aberta, 1 = Recebida/Finalizada
        public virtual ICollection<CompraItens> Itens { get; set; } = new List<CompraItens>();
    }
}
