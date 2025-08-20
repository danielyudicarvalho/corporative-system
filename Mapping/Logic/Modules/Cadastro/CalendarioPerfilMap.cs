using Domain.Logic.Entities.Cadastro.Calendario;

namespace Mapping.Logic.Modules.Cadastro
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class CalendarioPerfilMap : EntityTypeConfiguration<CalendarioPerfil>
    {
        public CalendarioPerfilMap()
        {
            HasKey(x => x.CalendarioPerfilID);
            ToTable("CalendarioPerfil","dbo");

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            // Relationships            

            HasRequired(x => x.Calendario).WithMany(x => x.Perfis).HasForeignKey(x => x.CalendarioID);
            HasRequired(x => x.Perfil).WithMany().HasForeignKey(x => x.PerfilID);
            HasRequired(x => x.Metodo).WithMany().HasForeignKey(x => x.MetodoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
