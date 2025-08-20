namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaCADINMap : EntityTypeConfiguration<DividaAtivaCADIN>
    {
        public DividaAtivaCADINMap()
        {
            HasKey(t => t.DividaAtivaCADINID);

            Property(t => t.NumeroAR).IsOptional().HasMaxLength(13);

            ToTable("DividaAtivaCADIN", "dbo");

            HasOptional(t => t.ProcessoAdmPostagem).WithMany(t => t.CADINsDividaAtiva).HasForeignKey(t => t.ProcessoAdmPostagemID);
        }
    }
}