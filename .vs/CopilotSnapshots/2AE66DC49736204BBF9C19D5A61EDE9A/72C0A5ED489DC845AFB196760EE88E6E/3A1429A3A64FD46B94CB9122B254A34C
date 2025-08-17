using Caixa.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace CAIXAVERSO
{
    public class CaixaDbContext : DbContext
    {
        public DbSet<Turma> Turmas => Set<Turma>();
        public DbSet<Aluno> Alunos => Set<Aluno>();
        public DbSet<Escola> Escolas => Set<Escola>();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var dbPath = Path.Combine(localAppData, "Caixa.db");
            optionsBuilder.UseSqlite("Data Source={}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Turma>()
                .HasIndex(turma => turma.Nome).IsUnique();
            // Relacionamento Turma-Escola
            modelBuilder.Entity<Turma>()
                .HasOne(t => t.Escola)
                .WithMany(e => e.Turmas)
                .HasForeignKey(t => t.EscolaId)
                .OnDelete(DeleteBehavior.Cascade);
            base.OnModelCreating(modelBuilder);
        }
    }
}
