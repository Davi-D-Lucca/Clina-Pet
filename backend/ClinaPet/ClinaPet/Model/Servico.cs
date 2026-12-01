using Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Windows.Markup;

namespace Model
{
    public class Servico
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;
        [MaxLength(500)]
        public string Descricao { get; set; } = string.Empty;
        [Precision(10,2)]
        public decimal Valor { get; set; }
        public CategoriaServico Categoria { get; set; }
    }
}
