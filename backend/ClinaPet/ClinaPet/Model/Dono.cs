using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace ClinaPet.Model
{
    public class Dono
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Animal> Animais { get; set; } = new List<Animal>();
    }
}
