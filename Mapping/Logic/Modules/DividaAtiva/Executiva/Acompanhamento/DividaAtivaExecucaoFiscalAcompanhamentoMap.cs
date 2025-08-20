using System.ComponentModel.DataAnnotations.Schema;
namespace Mapping.Logic.Modules.DividaAtiva.Executiva.Acompanhamento
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    public class DividaAtivaExecucaoFiscalAcompanhamentoMap : EntityTypeConfiguration<DividaAtivaExecucaoFiscalAcompanhamento>
    {
        public DividaAtivaExecucaoFiscalAcompanhamentoMap()
        {
            HasKey(x =>x.DividaAtivaExecucaoFiscalAcompanhamentoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DividaAtivaExecucaoFiscalAcompanhamento", "dbo");


            HasRequired(t => t.CobrancaExecucaoFiscal).WithMany(x => x.Acompanhamentos)
                .HasForeignKey(x => x.DividaAtivaCobrancaExecucaoFiscalID);

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}
