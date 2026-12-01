using Enums;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class Servico
    {
        [Key]
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public CategoriaServico Categoria { get; set; }
    }
}
