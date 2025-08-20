namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaCobrancaMap : EntityTypeConfiguration<DividaAtivaCobranca>
    {
        public DividaAtivaCobrancaMap()
        {
            HasKey(t => t.DividaAtivaCobrancaID);

            Property(t => t.FaseValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoCobrancaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoPagamentoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DividaAtivaCobranca", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.CertidaoDividaAtiva).WithMany(t => t.Cobrancas).HasForeignKey(t => t.DividaAtivaCertidaoID);
            HasOptional(t => t.CartaCobranca).WithMany(t => t.Cobrancas).HasForeignKey(t => t.DividaAtivaCartaCobrancaID);
            HasOptional(t => t.CADIN).WithMany(t => t.Cobrancas).HasForeignKey(t => t.DividaAtivaCADINID);
            HasOptional(t => t.ControlePagamentoValido).WithMany().HasForeignKey(t => t.DividaAtivaCobrancaControlePagamentoValidoID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}