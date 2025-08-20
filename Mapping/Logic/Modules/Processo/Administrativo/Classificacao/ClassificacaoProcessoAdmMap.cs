using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Processo.Administrativo.Classificacao;

namespace Mapping.Logic.Modules.Processo.Administrativo.Classificacao
{
    public class ClassificacaoProcessoAdmMap : EntityTypeConfiguration<ClassificacaoProcessoAdm>
    {
        public ClassificacaoProcessoAdmMap()
        {
            HasKey(x => x.ClassificacaoProcessoAdmID);

            ToTable("ClassificacaoProcessoAdm", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.Servico).WithMany().HasForeignKey(x => x.ServicoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
