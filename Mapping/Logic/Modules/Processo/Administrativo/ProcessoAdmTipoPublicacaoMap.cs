using Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;

namespace Mapping.Logic.Modules.Processo.Administrativo
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAdmTipoPublicacaoMap : EntityTypeConfiguration<ProcessoAdmTipoPublicacao>
    {
        public ProcessoAdmTipoPublicacaoMap()
        {
            HasKey(t => t.ProcessoAdmTipoPublicacaoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAdmTipoPublicacao", "dbo");

            HasRequired(t => t.ProcessoAdministrativo).WithMany(t => t.TipoPublicacoes).HasForeignKey(t => t.ProcessoAdministrativoID);
            HasRequired(t => t.TipoPublicacaoProcessoAdm).WithMany(t => t.TipoPublicacoes).HasForeignKey(t => t.TipoPublicacaoProcessoAdmID);
            HasRequired(t => t.AreaCadastro).WithMany().HasForeignKey(t => t.AreaCadastroID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}