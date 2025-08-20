namespace Mapping.Logic.Modules.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAIJulgamentoRelatorMap : EntityTypeConfiguration<ProcessoAIJulgamentoRelator>
    {
        public ProcessoAIJulgamentoRelatorMap()
        {
            HasKey(x => x.ProcessoAIJulgamentoRelatorID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoPenalidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoTextoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAIJulgamentoRelator", "dbo");

            HasRequired(t => t.Julgamento).WithMany(t => t.HistoricoRelatores).HasForeignKey(t => t.ProcessoAIJulgamentoID);
            HasRequired(t => t.Relator).WithMany(t => t.JulgamentosRelatores).HasForeignKey(t => t.RelatorPessoaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.Documento).WithMany().HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasOptional(t => t.MotivoPenalidade).WithMany().HasForeignKey(t => t.ProcessoMotivoID);
            HasOptional(t => t.MotivoAlterarSituacao).WithMany().HasForeignKey(t => t.ProcessoMotivoAlterarSituacaoID);
            HasOptional(t => t.UsuarioAlterarSituacao).WithMany().HasForeignKey(t => t.UsuarioAlterarSituacaoID);
        }
    }
}