namespace Mapping.Logic.Modules.Autenticacao
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Autenticacao;
    public class UsuarioHistoricoRedefinirSenhaMap : EntityTypeConfiguration<UsuarioHistoricoRedefinirSenha>
    {
        public UsuarioHistoricoRedefinirSenhaMap()
        {
            HasKey(x => x.UsuarioHistoricoRedefinirSenhaID);

            ToTable("UsuarioHistoricoRedefinirSenha", "dbo");

            HasRequired(x => x.Usuario)
                .WithMany(x => x.HistoricoRedefinicoesDeSenha)
                .HasForeignKey(x => x.UsuarioID);
        }
    }
}
