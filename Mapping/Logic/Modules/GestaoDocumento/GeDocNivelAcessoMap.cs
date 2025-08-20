namespace Mapping.Logic.Modules.GestaoDocumento
{
    using Domain.Logic.Entities.GestaoDocumento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class GeDocNivelAcessoMap : EntityTypeConfiguration<GeDocNivelAcesso>
    {
        public GeDocNivelAcessoMap()
        {
            HasKey(x => x.GeDocNivelAcessoID);

            Property(x => x.GrupoPerfilValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("GeDocNivelAcesso", "dbo");

            HasRequired(x => x.Documento).WithMany(t => t.Niveis).HasForeignKey(x => x.GeDocID);
            HasOptional(x => x.Perfil).WithMany().HasForeignKey(x => x.PerfilID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}