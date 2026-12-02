using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PetCatApi.Models
{
    public class Doacao
    {
        public int Id { get; set; }
        public string EnderecoDoador { get; set; } = string.Empty;
        public DateTime? DataPrevisao { get; set; }
        public string? ConsultaProdutos { get; set; }
        public string? AprovacaoDoacao { get; set; }

        public List<Item> Itens { get; set; } = new List<Item>();
    }
}
