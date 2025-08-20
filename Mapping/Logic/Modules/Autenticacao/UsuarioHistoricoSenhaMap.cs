namespace Mapping.Logic.Modules.Autenticacao
{
    using Domain.Logic.Entities.Autenticacao;
    using System.Data.Entity.ModelConfiguration;

    public class UsuarioHistoricoSenhaMap : EntityTypeConfiguration<UsuarioHistoricoSenha>
    {
        public UsuarioHistoricoSenhaMap()
        {
            HasKey(x => x.UsuarioHistoricoSenhaID);

            ToTable("UsuarioHistoricoSenha", "dbo");

            HasRequired(x => x.Usuario).WithMany(x => x.HistoricoSenhas).HasForeignKey(x => x.UsuarioID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.HistoricoRedefinirSenha).WithMany().HasForeignKey(x => x.UsuarioHistoricoRedefinirSenhaID);
        }
    }
}
