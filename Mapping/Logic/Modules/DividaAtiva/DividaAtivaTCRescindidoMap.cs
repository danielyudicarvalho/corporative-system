namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaTCRescindidoMap : EntityTypeConfiguration<DividaAtivaTCRescindido>
    {
        public DividaAtivaTCRescindidoMap()
        {
            HasKey(x => x.DividaAtivaID);

            ToTable("DividaAtivaTCRescindido", "dbo");

            HasRequired(t => t.DividaAtiva).WithOptional(t => t.TermoConfissaoRescindido);
            HasOptional(x => x.RecuperacaoCredito).WithMany().HasForeignKey(x => x.RecuperacaoCreditoID);
            HasOptional(x => x.DividaAtivaTermoConfissao).WithMany().HasForeignKey(x => x.DividaAtivaTermoConfissaoID);

            HasMany(t => t.Parcelas).WithMany().Map(m =>
            {
                m.ToTable("DividaAtivaTCRescindidoParcela");
                m.MapLeftKey("DividaAtivaTCRescindidoID");
                m.MapRightKey("DividaAtivaParcelaRescindidaID");
            });
        }
    }
}