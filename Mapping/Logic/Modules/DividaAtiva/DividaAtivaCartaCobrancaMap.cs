namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaCartaCobrancaMap : EntityTypeConfiguration<DividaAtivaCartaCobranca>
    {
        public DividaAtivaCartaCobrancaMap()
        {
            HasKey(t => t.DividaAtivaCartaCobrancaID);

            Property(t => t.NumeroAR).IsOptional().HasMaxLength(13);

            ToTable("DividaAtivaCartaCobranca", "dbo");
            
            HasOptional(t => t.ProcessoAdmDocumento).WithMany().HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasOptional(t => t.ProcessoAdmPostagem).WithMany(t => t.CartasCobrancaDividaAtiva).HasForeignKey(t => t.ProcessoAdmPostagemID);
            HasOptional(t => t.EnderecoCorrespondencia).WithMany().HasForeignKey(t => t.EnderecoCorrespondenciaID);
        }
    }
}