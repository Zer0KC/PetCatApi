using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using PetCatApi.Models;

namespace PetCatApi.Data
{
    public class DataContext : DbContext
    {
        // ctor --> Cria um construtor (Atalho)
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }

        public DbSet<Doacao> TB_DOACOES { get; set; }
        public DbSet<Item> TB_ITENS { get; set; }
        public DbSet<Movimento> TB_MOVIMENTOS { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Doacao>().ToTable("TB_DOACOES");
            modelBuilder.Entity<Item>().ToTable("TB_ITENS");
            modelBuilder.Entity<Movimento>().ToTable("TB_MOVIMENTOS");

            // MAPEAMENTO DA TABELA DE DOACOES (nomes das colunas iguais aos do DER)
            modelBuilder.Entity<Doacao>().HasKey(d => d.Id);

            modelBuilder.Entity<Doacao>()
                .Property(d => d.Id)
                .HasColumnName("idDoacao");

            // Define que se a aprovação não for informada, o valor padrão será Pendente
            modelBuilder.Entity<Doacao>()
                .Property(d => d.AprovacaoDoacao)
                .HasDefaultValue("Pendente");

            modelBuilder.Entity<Doacao>()
                .Property(d => d.DataPrevisao)
                .HasColumnType("date");

            // MAPEAMENTO DA TABELA DE MOVIMENTOS
            modelBuilder.Entity<Movimento>().HasKey(m => m.Id);

            modelBuilder.Entity<Movimento>()
                .Property(m => m.Id)
                .HasColumnName("idMovimentos");

            modelBuilder.Entity<Movimento>()
                .Property(m => m.NomeDoador)
                .HasColumnName("Nome_Doador");

            // MAPEAMENTO DA TABELA DE ITENS
            modelBuilder.Entity<Item>().HasKey(i => i.Id);

            modelBuilder.Entity<Item>()
                .Property(i => i.Id)
                .HasColumnName("idItens");

            modelBuilder.Entity<Item>()
                .Property(i => i.DoacaoId)
                .HasColumnName("idDoacao");

            modelBuilder.Entity<Item>()
                .Property(i => i.MovimentoId)
                .HasColumnName("idMovimentos");

            modelBuilder.Entity<Item>()
                .Property(i => i.QuantidadePrevista)
                .HasColumnName("Quantidade_Prevista");

            modelBuilder.Entity<Item>()
                .Property(i => i.QuantidadeRealizada)
                .HasColumnName("Quantidade_Realizada");

            modelBuilder.Entity<Item>()
                .Property(i => i.Data2)
                .HasColumnName("Data_2")
                .HasColumnType("date");

            // Relacionamento One to Many (Doação tem muitos Itens)
            modelBuilder.Entity<Doacao>()
                .HasMany(d => d.Itens)
                .WithOne(i => i.Doacao)
                .HasForeignKey(i => i.DoacaoId)
                .IsRequired();

            // Relacionamento One to Many (Movimento tem muitos Itens; o item pode ainda não ter movimento)
            modelBuilder.Entity<Movimento>()
                .HasMany(m => m.Itens)
                .WithOne(i => i.Movimento)
                .HasForeignKey(i => i.MovimentoId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<string>()
                .HaveColumnType("varchar")
                .HaveMaxLength(200);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings => warnings
                .Ignore(RelationalEventId.PendingModelChangesWarning));
        }
    }
}
