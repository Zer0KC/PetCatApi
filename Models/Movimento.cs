using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PetCatApi.Models
{
    public class Movimento
    {
        public int Id { get; set; }
        public string? Sequencial { get; set; }
        public string NomeDoador { get; set; } = string.Empty;
        public string Quantidade { get; set; } = string.Empty;

        [JsonIgnore]
        public List<Item> Itens { get; set; } = new List<Item>();
    }
}
