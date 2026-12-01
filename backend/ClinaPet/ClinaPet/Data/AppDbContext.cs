using Model;
using Microsoft.EntityFrameworkCore;

namespace ClinaPet.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Animal> Animal { get; set; }
        public DbSet<Dono> Dono { get; set; }
        public DbSet<Servico> Servicos { get; set; }
        public DbSet<Agendamento> Agendamento { get; set; }
    }
}
