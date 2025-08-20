using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Administracao;

namespace Mapping.Logic.Modules.Administracao
{
    public class AuditoriaMap : EntityTypeConfiguration<Auditoria>
    {
        public AuditoriaMap()
        {
            // Primary Key
            this.HasKey(t => t.AuditoriaID);
          

            // Table & Column Mappings
            this.ToTable("Auditoria");
            
            // Relationships

            this.HasRequired(t => t.Usuario)
                .WithMany()
                .HasForeignKey(d => d.UsuarioID);


            this.HasRequired(t => t.GrupoAcessoPerfil)
                .WithMany()
                .HasForeignKey(d => d.GrupoAcessoPerfilID);

            this.Ignore(x => x.DataFinal);
        }
    }
}
