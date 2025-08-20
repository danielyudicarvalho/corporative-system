namespace Mapping.Logic.Modules.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAIJulgamentoInstrucaoTecnicaMap : EntityTypeConfiguration<ProcessoAIJulgamentoInstrucaoTecnica>
    {
        public ProcessoAIJulgamentoInstrucaoTecnicaMap()
        {
            HasKey(x => x.ProcessoAIJulgamentoInstrucaoTecnicaID);

            Property(t => t.SituacaoPenalidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAIJulgamentoInstrucaoTecnica", "dbo");

            HasRequired(x => x.Julgamento).WithMany(x => x.HistoricoInstrucaoTecnicas).HasForeignKey(x => x.ProcessoAIJulgamentoID);
            HasRequired(x => x.AnalistaTecnico).WithMany(x=>x.JulgamentosInstrucoesTecnicas).HasForeignKey(x => x.AnalistaTecnicoPessoaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Documento).WithMany(t => t.InstrucoesTecnicasProcessoAI).HasForeignKey(x => x.ProcessoAdmDocumentoID);
            HasOptional(x => x.MotivoPenalidade).WithMany().HasForeignKey(x => x.MotivoPenalidadeID);
        }
    }
}