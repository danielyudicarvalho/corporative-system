namespace Mapping.Logic.Modules.Autenticacao
{
    using Domain.Logic.Entities.Autenticacao;
    using System.Data.Entity.ModelConfiguration;

    public class UsuarioAcessoGovBrMap : EntityTypeConfiguration<UsuarioAcessoGovBr>
    {
        public UsuarioAcessoGovBrMap()
        {

            ToTable("UsuarioAcessoGovBr", "dbo");

        }
    }
}
