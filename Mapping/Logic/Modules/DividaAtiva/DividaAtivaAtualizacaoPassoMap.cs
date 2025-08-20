namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaAtualizacaoPassoMap : EntityTypeConfiguration<DividaAtivaAtualizacaoPasso>
    {
        public DividaAtivaAtualizacaoPassoMap()
        {
            HasKey(t => t.DividaAtivaAtualizacaoPassoID);

            Property(t => t.PassoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DividaAtivaAtualizacaoPasso", "dbo");

            HasRequired(t => t.DividaAtiva).WithMany(t => t.Passos).HasForeignKey(t => t.DividaAtivaID);
            HasRequired(t => t.Usuario).WithMany().HasForeignKey(t => t.UsuarioID);
        }
    }
}