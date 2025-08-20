namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaSolicitacaoHistoricoMap : EntityTypeConfiguration<DiariaSolicitacaoHistorico>
    {
        public DiariaSolicitacaoHistoricoMap()
        {
            HasKey(t => t.DiariaSolicitacaoHistoricoID);

            Property(t => t.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoBeneficiarioValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoParticipacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.MotivoRejeicaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaSolicitacaoHistorico", "dbo");

            HasRequired(t => t.Solicitacao).WithMany(t => t.Historicos).HasForeignKey(t => t.DiariaSolicitacaoID);
            HasOptional(t => t.PessoaFisica).WithMany().HasForeignKey(t => t.PessoaFisicaID);
            HasOptional(t => t.Motivo).WithMany().HasForeignKey(t => t.DiariaMotivoID);
            HasOptional(t => t.AgendaReuniao).WithMany().HasForeignKey(t => t.AgendaReuniaoID);
            HasOptional(t => t.AlcadaAprovacao).WithMany().HasForeignKey(t => t.DiariaAlcadaAprovacaoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
        }
    }
}