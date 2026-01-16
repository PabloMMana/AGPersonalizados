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
        public int FornecedorId { get; set; } 
        public string descricao { get; set; }
        public decimal ValorTotal { get; set; }
        public int Status { get; set; } 
        public virtual ICollection<CompraItens> Itens { get; set; } = new List<CompraItens>();
    }
}
