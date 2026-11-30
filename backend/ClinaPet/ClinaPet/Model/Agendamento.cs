namespace ClinaPet.Model
{
    public class Agendamento
    {
        public int Id { get; set; }
        public string NomeFuncionario { get; set; }
        public DateTime DatHoraAgendamento { get; set; }
        public DateTime DatHoraFinalizar { get; set; }
        public Dono DonoAnimal { get; set; }
        public Servicos Servico { get; set; }
    }
}
