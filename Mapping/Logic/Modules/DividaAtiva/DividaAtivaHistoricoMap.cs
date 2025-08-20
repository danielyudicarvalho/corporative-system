namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaHistoricoMap : EntityTypeConfiguration<DividaAtivaHistorico>
    {
        public DividaAtivaHistoricoMap()
        {
            HasKey(x => x.DividaAtivaHistoricoID);

            ToTable("DividaAtivaHistorico", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.DividaAtiva).WithMany(x => x.Historicos).HasForeignKey(x => x.DividaAtivaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
        }
    }
}
