    using System.Text.Json.Serialization;
    using System.ComponentModel.DataAnnotations;


namespace AGPersonalizados.Domain.Entities
    {
        public class Estoque
        {
        public int Id { get; set; }

        [Required] 
        public int Quantidade { get; set; }

        [Required] 
        public int ProdutoId { get; set; }

        [JsonIgnore]
        
        public Produto? Produto { get; set; }
    }
    }
