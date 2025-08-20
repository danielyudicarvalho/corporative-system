namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaTermoConfissaoParcelaMap : EntityTypeConfiguration<DividaAtivaTermoConfissaoParcela>
    {
        public DividaAtivaTermoConfissaoParcelaMap()
        {
            HasKey(t => t.DividaAtivaTermoConfissaoParcelaID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoBaixaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.NossoNumero).HasMaxLength(18);

            ToTable("DividaAtivaTermoConfissaoParcela", "dbo");

            HasRequired(t => t.TermoConfissao).WithMany(t => t.Parcelas).HasForeignKey(t => t.DividaAtivaTermoConfissaoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.Boleto).WithMany().HasForeignKey(t => t.BoletoID);
            HasOptional(t => t.UsuarioBaixaManual).WithMany().HasForeignKey(t => t.UsuarioBaixaManualID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(x => x.ParcelaSubstituida).WithMany(x => x.ParcelasSubstitutas).HasForeignKey(x => x.DividaAtivaTermoConfissaoParcelaSubstituidaID);

            HasMany(t => t.Guias).WithMany().Map(m =>
            {
                m.ToTable("DividaAtivaTermoConfissaoParcelaGuia");
                m.MapLeftKey("DividaAtivaTermoConfissaoParcelaID");
                m.MapRightKey("GuiaID");
            });
        }
    }
}