using Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;

namespace Mapping.Logic.Modules.Processo.Administrativo
{
    using System.Data.Entity.ModelConfiguration;
    using System.ComponentModel.DataAnnotations.Schema;

    public class TipoPublicacaoProcessoAdmMap : EntityTypeConfiguration<TipoPublicacaoProcessoAdm>
    {
        public TipoPublicacaoProcessoAdmMap()
        {
            HasKey(t => t.TipoPublicacaoProcessoAdmID);

            Property(t => t.Descricao).IsRequired().HasMaxLength(200);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("TipoPublicacaoProcessoAdm", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}