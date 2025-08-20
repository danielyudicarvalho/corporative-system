namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaSolicitacaoMap : EntityTypeConfiguration<DiariaSolicitacao>
    {
        public DiariaSolicitacaoMap()
        {
            HasKey(t => t.DiariaSolicitacaoID);

            Property(t => t.Nome).IsRequired().HasMaxLength(256);
            Property(t => t.TipoBeneficiarioValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoParticipacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UltimaAcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaSolicitacao", "dbo");

            HasOptional(t => t.ProcessoAdministrativo).WithMany(t => t.Diarias).HasForeignKey(t => t.ProcessoAdministrativoID);
            HasOptional(t => t.SolicitacaoPai).WithMany(t => t.SolicitacoesSubstitutas).HasForeignKey(t => t.DiariaSolicitacaoPaiID);
            HasOptional(t => t.SolicitacaoOrigemCopia).WithMany(t => t.SolicitacoesCopiasFilhas).HasForeignKey(t => t.DiariaSolicitacaoOrigemCopiaID);
            HasRequired(t => t.PessoaFisica).WithMany(t => t.Diarias).HasForeignKey(t => t.PessoaFisicaID);
            HasOptional(t => t.Protocolo).WithMany().HasForeignKey(t => t.ProtocoloID);
            HasOptional(t => t.AgendaReuniao).WithMany(t => t.SolicitacoesDiarias).HasForeignKey(t => t.AgendaReuniaoID);
            HasOptional(t => t.AlcadaAprovacao).WithMany().HasForeignKey(t => t.DiariaAlcadaAprovacaoID);
            HasOptional(t => t.Autorizador).WithMany().HasForeignKey(t => t.DiariaAutorizadorID);
            HasOptional(t => t.Motivo).WithMany().HasForeignKey(t => t.DiariaMotivoID);
            HasOptional(t => t.MotivoBloqueio).WithMany().HasForeignKey(t => t.DiariaMotivoBloqueioID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(t => t.UsuarioAutorizador).WithMany().HasForeignKey(t => t.UsuarioAutorizadorID);
            HasOptional(t => t.DisponibilidadeOrcamentariaValida).WithMany().HasForeignKey(t => t.DiariaSolicitacaoDisponibilidadeOrcamentariaValidaID);
            HasOptional(t => t.PrestacaoContaValida).WithMany().HasForeignKey(t => t.DiariaPrestacaoContaValidaID);
            HasOptional(t => t.DevolucaoValorValida).WithMany().HasForeignKey(t => t.DiariaDevolucaoValorValidaID);
            HasOptional(t => t.DiariaCotacaoValida).WithMany().HasForeignKey(x => x.DiariaCotacaoValidaID);

            Ignore(t => t.Anexo);
        }
    }
}