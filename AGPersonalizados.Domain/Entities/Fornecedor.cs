using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AGPersonalizados.Domain.Entities
{
    public class Fornecedor
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string CNPJ { get; set; }       
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string Endereco { get; set; }
        public string? DTCad { get; set; }
        public int? Ativo { get; set; }


    }
}
