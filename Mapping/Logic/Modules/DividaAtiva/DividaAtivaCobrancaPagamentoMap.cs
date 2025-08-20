namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaCobrancaPagamentoMap : EntityTypeConfiguration<DividaAtivaCobrancaPagamento>
    {
        public DividaAtivaCobrancaPagamentoMap()
        {
            HasKey(t => t.DividaAtivaCobrancaPagamentoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DividaAtivaCobrancaPagamento", "dbo");

            HasOptional(t => t.Titulo).WithMany().HasForeignKey(t => t.TituloID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(x => x.TituloHonorariosSucumbencia).WithMany().HasForeignKey(x => x.TituloHonorariosSucumbenciaID);
            HasOptional(t => t.DividaAtivaTermoConfissao).WithMany(t => t.Pagamentos).HasForeignKey(t => t.DividaAtivaTermoConfissaoID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}