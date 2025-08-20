namespace Mapping.Logic.Modules.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAIHistoricoMap : EntityTypeConfiguration<ProcessoAIHistorico>
    {
        public ProcessoAIHistoricoMap()
        {
            HasKey(x => x.ProcessoAIHistoricoID);

            ToTable("ProcessoAIHistorico", "dbo");

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.ModalidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(t => t.ProcessoAutoInfracao).WithMany(t => t.Historicos).HasForeignKey(x => x.ProcessoAutoInfracaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(t => t.ProcessoAdministrativo).WithMany().HasForeignKey(x => x.ProcessoAdministrativoID);
            HasOptional(t => t.ProcessoAIJulgamento).WithMany().HasForeignKey(x => x.ProcessoAIJulgamentoID);
            HasOptional(t => t.ProcessoMotivo).WithMany().HasForeignKey(x => x.ProcessoMotivoID);
            HasOptional(t => t.ProcessoMotivoModalidade).WithMany().HasForeignKey(x => x.ProcessoMotivoModalidadeID);
            HasOptional(t => t.ProcessoAIInstanciaJulgadora).WithMany().HasForeignKey(x => x.ProcessoAIInstanciaJulgadoraID);
        }
    }
}
