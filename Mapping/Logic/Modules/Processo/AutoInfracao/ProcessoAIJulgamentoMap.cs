namespace Mapping.Logic.Modules.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAIJulgamentoMap : EntityTypeConfiguration<ProcessoAIJulgamento>
    {
        public ProcessoAIJulgamentoMap()
        {
            HasKey(t => t.ProcessoAIJulgamentoID);

            Property(t => t.TipoSessaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.NivelInstanciaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoPenalidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAIJulgamento", "dbo");

            HasRequired(t => t.ProcessoAutoInfracao).WithMany(t => t.Julgamentos).HasForeignKey(t => t.ProcessoAutoInfracaoID);
            HasRequired(t => t.ProcessoAIInstanciaJulgadora).WithMany().HasForeignKey(t => t.ProcessoAIInstanciaJulgadoraID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.RelatorProcesso).WithMany(t => t.Julgamentos).HasForeignKey(t => t.RelatorProcessoID);
            HasOptional(t => t.ProcessoAIJulgamentoRelator).WithMany().HasForeignKey(t => t.ProcessoAIJulgamentoRelatorID);
            HasOptional(t => t.InstrucaoTecnica).WithMany().HasForeignKey(t => t.ProcessoAIJulgamentoInstrucaoTecnicaID);
            HasOptional(t => t.ProcessoAdmDocumento).WithMany(t => t.DecisoesInstanciasProcessoAI).HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasOptional(t => t.ProcessoAIJulgamentoAnterior).WithMany().HasForeignKey(t => t.ProcessoAIJulgamentoAnteriorID);
            HasOptional(t => t.Titulo).WithMany(t => t.JulgamentosProcessoAI).HasForeignKey(t => t.TituloID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(x => x.Postagem).WithMany(x => x.ProcessoAIJulgamentos).HasForeignKey(x => x.ProcessoAdmPostagemID);

            Ignore(t => t.Anexo);
        }
    }
}