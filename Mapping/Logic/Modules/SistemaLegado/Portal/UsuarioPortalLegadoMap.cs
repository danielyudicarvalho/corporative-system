namespace Mapping.Logic.Modules.SistemaLegado.Portal
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Legado.Portal;
    public class UsuarioPortalLegadoMap : EntityTypeConfiguration<UsuarioPortalLegado>
    {
        public UsuarioPortalLegadoMap()
        {
            HasKey(x => x.Id);

            ToTable("wt_users");

            Property(t => t.Id).HasColumnName("uid");
            Property(t => t.CpfCnpj).HasColumnName("question2");
            Property(t => t.NomeUsuario).HasColumnName("name");
            Property(t => t.Email).HasColumnName("email");
            Property(t => t.Senha).HasColumnName("password");
            Property(t => t.DataUltimoAcesso).HasColumnName("lastvisit");
        }
    }
}
