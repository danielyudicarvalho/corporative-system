namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class DividaAtivaParcelaRescindidaMap : EntityTypeConfiguration<DividaAtivaParcelaRescindida>
    {
        public DividaAtivaParcelaRescindidaMap()
        {
            HasKey(x => x.DividaAtivaParcelaRescindidaID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Ignore(x => x.ValorCorrigido);

            ToTable("DividaAtivaParcelaRescindida", "dbo");

            HasOptional(x => x.AnuidadeEmpresaParcela).WithMany().HasForeignKey(x => x.AnuidadeEmpresaParcelaID);
            HasOptional(x => x.AnuidadeProfissionalParcela).WithMany().HasForeignKey(x => x.AnuidadeProfissionalParcelaID);
            HasOptional(x => x.RecuperacaoCreditoParcela).WithMany().HasForeignKey(x => x.RecuperacaoCreditoParcelaID);
            HasOptional(x => x.TermoConfissaoParcela).WithMany().HasForeignKey(x => x.DividaAtivaTermoConfissaoParcelaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}