using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace Model
{
    public class Dono
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;
        [MaxLength(20)]
        public string? Telefone { get; set; }
        public List<Animal> Animais { get; set; } = new List<Animal>();
    }
}
