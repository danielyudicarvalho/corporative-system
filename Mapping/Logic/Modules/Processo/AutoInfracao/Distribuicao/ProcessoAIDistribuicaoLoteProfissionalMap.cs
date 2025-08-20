using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;

namespace Mapping.Logic.Modules.Processo.AutoInfracao.Distribuicao
{
    public class ProcessoAIDistribuicaoLoteProfissionalMap : EntityTypeConfiguration<ProcessoAIDistribuicaoLoteProfissional>
    {
        public ProcessoAIDistribuicaoLoteProfissionalMap()
        {
            HasKey(x => x.ProcessoAIDistribuicaoLoteProfissionalID);

            ToTable("ProcessoAIDistribuicaoLoteProfissional", "dbo");
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.DistribuicaoEmLote).WithMany(x=>x.Profissionais).HasForeignKey(x => x.ProcessoAIDistribuicaoLoteID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.Conselheiro).WithMany().HasForeignKey(x => x.ConselheiroPessoaID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
