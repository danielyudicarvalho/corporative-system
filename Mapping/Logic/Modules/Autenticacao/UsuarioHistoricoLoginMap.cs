namespace Mapping.Logic.Modules.Autenticacao
{
    using Domain.Logic.Entities.Autenticacao;
    using System.Data.Entity.ModelConfiguration;

    public class UsuarioHistoricoLoginMap : EntityTypeConfiguration<UsuarioHistoricoLogin>
    {
        public UsuarioHistoricoLoginMap()
        {
            HasKey(t => t.UsuarioHistoricoLoginID);

            Property(t => t.Ip).IsOptional().HasMaxLength(40);

            ToTable("UsuarioHistoricoLogin", "dbo");

            HasRequired(t => t.Usuario).WithMany(t => t.HistoricosLogins).HasForeignKey(t => t.UsuarioID);
            HasRequired(t => t.GrupoAcessoPerfil).WithMany().HasForeignKey(t => t.GrupoAcessoPerfilID);
        }
    }
}
