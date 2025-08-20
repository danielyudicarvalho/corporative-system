namespace Mapping.Logic.Modules.Autenticacao
{
    using Domain.Logic.Entities.Autenticacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class MetodoMap : EntityTypeConfiguration<Metodo>
    {
        public MetodoMap()
        {
            HasKey(t => t.MetodoID);

            Property(t => t.Acao).IsRequired().HasMaxLength(500);
            Property(t => t.NomeApresentacao).IsRequired().HasMaxLength(100);
            Property(t => t.Controle).IsRequired().HasMaxLength(50);
            Property(t => t.UrlAcesso).IsRequired().HasMaxLength(550);
            Property(t => t.Alias).IsOptional().HasMaxLength(50);
            Property(t => t.OperacaoID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("Metodo", "dbo");

            HasRequired(t => t.Modulo).WithMany(t => t.Metodos).HasForeignKey(d => d.ModuloID);
            HasOptional(t => t.MetodoPai).WithMany(t => t.MetodosFilhos).HasForeignKey(d => d.MetodoPaiID);
        }
    }
}