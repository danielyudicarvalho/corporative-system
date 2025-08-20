using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.GestaoPessoal;

namespace Mapping.Logic.Modules.GestaoPessoal
{
    public class FolhaPagamentoMap : EntityTypeConfiguration<FolhaPagamento>
    {
        public FolhaPagamentoMap()
        {
            HasKey(x => x.FolhaPagamentoID);

            ToTable("FolhaPagamento", "dbo");

            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(u => u.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtivacao).WithMany().HasForeignKey(u => u.UsuarioAtivacaoID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(u => u.UsuarioAtualizacaoID);
        }
    }
}
