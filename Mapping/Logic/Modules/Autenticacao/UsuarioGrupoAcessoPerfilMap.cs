using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Autenticacao;

namespace Mapping.Logic.Modules.Autenticacao
{
    public class UsuarioGrupoAcessoPerfilMap : EntityTypeConfiguration<UsuarioGrupoAcessoPerfil>
    {
        public UsuarioGrupoAcessoPerfilMap()
        {
            // Primary Key
            this.HasKey(t => new { t.UsuarioID, t.GrupoAcessoPerfilID });

            // Properties
            

            this.Property(t => t.SituacaoID)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            

            // Table & Column Mappings
            this.ToTable("UsuarioGrupoAcessoPerfil","dbo");
            this.Property(t => t.UsuarioID).HasColumnName("UsuarioID");
            this.Property(t => t.GrupoAcessoPerfilID).HasColumnName("GrupoAcessoPerfilID");
            this.Property(t => t.SituacaoID).HasColumnName("SituacaoID");
            this.Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            this.Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

            // Relationships
            this.HasRequired(t => t.GrupoAcessoPerfil)
                .WithMany(t => t.UsuarioGrupoAcessoPerfils)
                .HasForeignKey(d => d.GrupoAcessoPerfilID);
            this.HasRequired(t => t.Usuario)
                .WithMany(t => t.UsuarioGrupoAcessoPerfils)
                .HasForeignKey(d => d.UsuarioID);
            

        }
    }
}
