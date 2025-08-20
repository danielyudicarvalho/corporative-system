namespace Mapping.Logic.Modules.Processo.AutoInfracao.Distribuicao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    public class ProcessoAIDistribuicaoLoteProcessoMap : EntityTypeConfiguration<ProcessoAIDistribuicaoLoteProcesso>
    {
        public ProcessoAIDistribuicaoLoteProcessoMap()
        {
            HasKey(x => x.ProcessoAIDistribuicaoLoteProcessoID);

            ToTable("ProcessoAIDistribuicaoLoteProcesso", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.ProcessoAutoInfracao).WithMany(x => x.DistribuicoesEmLote).HasForeignKey(x => x.ProcessoAutoInfracaoID);
            HasRequired(x => x.DistribuicaoEmLote).WithMany(x => x.Processos).HasForeignKey(x => x.ProcessoAIDistribuicaoLoteID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.ProfissionalDistribuicao).WithMany(x=>x.ProcessosDistribuicao).HasForeignKey(x => x.ProcessoAIDistribuicaoLoteProfissionalID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

        }
    }
}
