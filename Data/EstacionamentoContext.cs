using Microsoft.EntityFrameworkCore;
using EstacionamentoBaratao.Models;

namespace EstacionamentoBaratao.Data
{
    public class EstacionamentoContext : DbContext
    {
        public EstacionamentoContext(DbContextOptions<EstacionamentoContext> opcoes)
            : base(opcoes)
        {
        }

        public DbSet<TabelaPreco> TabelasPreco { get; set; }
        public DbSet<RegistroVeiculo> Registros { get; set; }
        public DbSet<HistoricoTabelaPreco> HistoricoTabelasPreco { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // RegistroVeiculo → TabelaPreco
            // Restrict impede exclusão de tabelas que possuem registros vinculados
            modelBuilder.Entity<RegistroVeiculo>()
                .HasOne(r => r.TabelaPreco)
                .WithMany(t => t.Registros)
                .HasForeignKey(r => r.TabelaPrecoId)
                .OnDelete(DeleteBehavior.Restrict);

            // HistoricoTabelaPreco → TabelaPreco
            // Cascade apaga o histórico se a tabela for removida
            modelBuilder.Entity<HistoricoTabelaPreco>()
                .HasOne(h => h.TabelaPreco)
                .WithMany(t => t.Historico)
                .HasForeignKey(h => h.TabelaPrecoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
