using Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Dono> Donos { get; set; }
        public DbSet<Animal> Animais { get; set; }
        public DbSet<Servico> Servicos { get; set; }
        public DbSet<Agendamento> Agendamento { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Animal N:1 Dono
            modelBuilder.Entity<Animal>()
                .HasOne(a => a.Dono)
                .WithMany(d => d.Animais)
                .HasForeignKey(a => a.DonoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Agendamento N:1 Animal
            modelBuilder.Entity<Agendamento>()
                .HasOne(a => a.Animal)
                .WithMany()
                .HasForeignKey(a => a.AnimalId)
                .OnDelete(DeleteBehavior.Restrict);

            // Agendamento N:1 Servico
            modelBuilder.Entity<Agendamento>()
                .HasOne(a => a.Servico)
                .WithMany()
                .HasForeignKey(a => a.ServicoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
