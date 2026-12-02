using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PetCatApi.Models
{
    public class Item
    {
        public int Id { get; set; }
        public int DoacaoId { get; set; }

        [JsonIgnore]
        public Doacao? Doacao { get; set; }

        public int? MovimentoId { get; set; }
        public Movimento? Movimento { get; set; }

        public string QuantidadePrevista { get; set; } = string.Empty;
        public string? QuantidadeRealizada { get; set; }
        public DateTime? Data2 { get; set; }
    }
}
