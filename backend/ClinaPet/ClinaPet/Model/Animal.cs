using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class Animal
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;
        [MaxLength(20)]
        public string Especie { get; set; } = string.Empty;
        [MaxLength(50)]
        public string? Raca { get; set; }
        public int DonoId { get; set; }
        public Dono Dono { get; set; } = null!;
    }
}
