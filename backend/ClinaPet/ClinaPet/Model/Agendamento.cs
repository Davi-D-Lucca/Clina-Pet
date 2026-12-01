using Enums;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class Agendamento
    {
        [Key]
        public int Id { get; set; }
        public string NomeFuncionario { get; set; } = string.Empty;
        public DateTime DataHoraAgendamento { get; set; }
        public DateTime DataHoraFinalizar { get; set; }
        public int IdDono { get; set; }
        public int IdServico { get; set; }
        public Dono DonoAnimal { get; set; } = null!;
        public Servico Servico { get; set; } = null!;
        public EstadoAgendamento EstadoAgendamento { get; set; }
        public string Observacao { get; set; }
    }
}
