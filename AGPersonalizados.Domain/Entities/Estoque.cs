    using System.Text.Json.Serialization;
    using System.ComponentModel.DataAnnotations;


namespace AGPersonalizados.Domain.Entities
    {
        public class Estoque
        {
        public int Id { get; set; }

        [Required] // Garante que a Quantidade é enviada
        public int Quantidade { get; set; }

        [Required] // Garante que o ProdutoId é enviado
        public int ProdutoId { get; set; }

        [JsonIgnore]
        // Mude para o tipo anulável (Produto?) se a validação padrão estiver falhando
        // public Produto Produto { get; set; }  // Se falhar, use: 
        public Produto? Produto { get; set; } // <--- TENTE ISSO
    }
    }
