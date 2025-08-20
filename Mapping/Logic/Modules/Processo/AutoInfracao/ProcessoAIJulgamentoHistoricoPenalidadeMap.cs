namespace Mapping.Logic.Modules.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAIJulgamentoHistoricoPenalidadeMap : EntityTypeConfiguration<ProcessoAIJulgamentoHistoricoPenalidade>
    {
        public ProcessoAIJulgamentoHistoricoPenalidadeMap()
        {
            HasKey(t => t.ProcessoAIJulgamentoHistoricoPenalidadeID);

            Property(t => t.SituacaoPenalidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAIJulgamentoHistoricoPenalidade", "dbo");

            HasRequired(t => t.Julgamento).WithMany(t => t.HistoricoPenalidades).HasForeignKey(t => t.ProcessoAIJulgamentoID);
            HasRequired(t => t.Motivo).WithMany().HasForeignKey(t => t.ProcessoMotivoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
        }
    }
}