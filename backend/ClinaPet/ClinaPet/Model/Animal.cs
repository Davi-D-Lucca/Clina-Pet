using System.ComponentModel.DataAnnotations;

namespace ClinaPet.Model
{
    public class Animal
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Raca { get; set; } = string.Empty;
        public Dono Dono { get; set; } = new Dono();
        public int IdDono { get; set; }
    }
}
