namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.Cotacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaCotacaoHistoricoMap : EntityTypeConfiguration<DiariaCotacaoHistorico>
    {
        public DiariaCotacaoHistoricoMap()
        {
            HasKey(x => x.DiariaCotacaoHistoricoID);

            Property(x => x.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaCotacaoHistorico", "dbo");

            HasRequired(x => x.Cotacao).WithMany(t => t.Historicos).HasForeignKey(x => x.DiariaCotacaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Motivo).WithMany().HasForeignKey(x => x.DiariaMotivoID);
        }
    }
}