namespace Mapping.Logic.Modules.Processo.AutoInfracao.Distribuicao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    public class ProcessoAIDistribuicaoLoteMap :EntityTypeConfiguration<ProcessoAIDistribuicaoLote>
    {
        public ProcessoAIDistribuicaoLoteMap()
        {
            HasKey(x => x.ProcessoAIDistribuicaoLoteID);

            ToTable("ProcessoAIDistribuicaoLote", "dbo");

            Property(x => x.SituacaoProcessoAIValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.NivelInstanciaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.ProcessosComInstrucao).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.InstanciaJulgadora).WithMany().HasForeignKey(x => x.ProcessoAIInstanciaJulgadoraID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.ProfissionalSistema).WithMany().HasForeignKey(x => x.ProfissionalPessoaID);
        }
    }
}
