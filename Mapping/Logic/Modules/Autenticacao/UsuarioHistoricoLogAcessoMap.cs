namespace Mapping.Logic.Modules.Autenticacao
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Autenticacao;
    public class UsuarioHistoricoLogAcessoMap : EntityTypeConfiguration<UsuarioHistoricoLogAcesso>
    {
        public UsuarioHistoricoLogAcessoMap()
        {
            ToTable("UsuarioHistoricoLogAcesso", "dbo");
            HasKey(x => x.UsuarioHistoricoLogAcessoID);


            HasRequired(x => x.GrupoAcessoPerfil).WithMany().HasForeignKey(x => x.GrupoAcessoPerfilID);
            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioID);
        }
    }
}
