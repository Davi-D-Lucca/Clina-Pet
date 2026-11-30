using ClinaPet.Enums;
using System.ComponentModel.DataAnnotations;

namespace ClinaPet.Model
{
    public class Servicos
    {
        [Key]
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public CategoriaServico Categoria { get; set; }
    }
}
