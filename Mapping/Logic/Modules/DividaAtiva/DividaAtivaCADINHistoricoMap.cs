namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaCADINHistoricoMap : EntityTypeConfiguration<DividaAtivaCADINHistorico>
    {
        public DividaAtivaCADINHistoricoMap()
        {
            HasKey(t => t.DividaAtivaCADINHistoricoID);

            Property(t => t.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoDataValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DividaAtivaCADINHistorico", "dbo");

            HasRequired(t => t.CADIN).WithMany(t => t.Historicos).HasForeignKey(t => t.DividaAtivaCADINID);
            HasRequired(t => t.Usuario).WithMany().HasForeignKey(t => t.UsuarioID);
        }
    }
}