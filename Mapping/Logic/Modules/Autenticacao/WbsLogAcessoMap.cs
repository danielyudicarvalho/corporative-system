namespace Mapping.Logic.Modules.Autenticacao
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Autenticacao;
    public class WbsLogAcessoMap : EntityTypeConfiguration<WbsLogAcesso>
    {
        public WbsLogAcessoMap()
        {
            HasKey(x => x.WbsLogAcessoID);

            ToTable("WbsLogAcesso", "dbo");

            HasOptional(x => x.UsuarioWbs).WithMany().HasForeignKey(x => x.UsuarioWbsID);
        }
    }
}
