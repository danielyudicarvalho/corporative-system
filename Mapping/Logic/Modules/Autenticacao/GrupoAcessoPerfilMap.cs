namespace Mapping.Logic.Modules.Autenticacao
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Autenticacao;
    public class GrupoAcessoPerfilMap : EntityTypeConfiguration<GrupoAcessoPerfil>
    {
        public GrupoAcessoPerfilMap()
        {
            // Primary Key
            this.HasKey(t => t.GrupoAcessoPerfilID);

            // Properties
           

            // Table & Column Mappings
            this.ToTable("GrupoAcessoPerfil");
            this.Property(t => t.PerfilID).HasColumnName("PerfilID");
            this.Property(t => t.GrupoAcessoID).HasColumnName("GrupoAcessoID");

            // Relationships
            this.HasRequired(t => t.GrupoAcesso)
                .WithMany(t => t.GrupoAcessoPerfils)
                .HasForeignKey(d => d.GrupoAcessoID);
            this.HasRequired(t => t.Perfil)
                .WithMany(t => t.GrupoAcessoPerfils)
                .HasForeignKey(d => d.PerfilID);

        }
    }
}
