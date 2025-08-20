namespace Mapping.Logic.Modules.DividaAtiva.Executiva.Acompanhamento
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    public class DividaAtivaExecucaoFiscalAcompanhamentoItemMap : EntityTypeConfiguration<DividaAtivaExecucaoFiscalAcompanhamentoItem>
    {
        public DividaAtivaExecucaoFiscalAcompanhamentoItemMap()
        {
            HasKey(x => x.DividaAtivaExecucaoFiscalAcompanhamentoItemID);

            Property(t => t.Texto);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DividaAtivaExecucaoFiscalAcompanhamentoItem", "dbo");

            HasRequired(x => x.Tipo).WithMany(x => x.Itens).HasForeignKey(x => x.ExecucaoFiscalAcompanhamentoTipoID);
            HasRequired(x => x.Acompanhamento).WithMany(x => x.Itens)
                .HasForeignKey(x => x.DividaAtivaExecucaoFiscalAcompanhamentoID);

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}
