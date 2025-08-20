namespace Mapping.Logic.Modules.DividaAtiva
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.DividaAtiva;
    public class DividaAtivaLivroMap : EntityTypeConfiguration<DividaAtivaLivro>
    {
        public DividaAtivaLivroMap()
        {
            ToTable("DividaAtivaLivro", "dbo");
            
            HasKey(x => x.DividaAtivaLivroID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);


            HasRequired(x => x.ProcessoAdministrativo).WithMany().HasForeignKey(x => x.ProcessoAdministrativoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.UsuarioFinalizacao).WithMany().HasForeignKey(x => x.UsuarioFinalizacaoID);
        }
    }
}
