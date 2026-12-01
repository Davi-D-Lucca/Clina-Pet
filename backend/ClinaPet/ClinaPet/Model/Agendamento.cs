using Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Model
{
    public class Agendamento
    {
        public int Id { get; set; }
        public DateTime DataHora { get; set; }
        public EstadoAgendamento EstadoAgendamento { get; set; } = EstadoAgendamento.Agendado;
        [MaxLength(500)]
        public string? Observacao { get; set; }
        [Precision(10, 2)]
        public decimal ValorCobrado { get; set; }

        public int AnimalId { get; set; }
        public Animal Animal { get; set; } = null!;

        public int ServicoId { get; set; }
        public Servico Servico { get; set; } = null!;
    }
}
