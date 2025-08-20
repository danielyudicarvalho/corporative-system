namespace Mapping.Logic.Modules.DividaAtiva.Executiva
{
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaCobrancaExecucaoFiscalMovimentoMap : EntityTypeConfiguration<DividaAtivaCobrancaExecucaoFiscalMovimento>
    {
        public DividaAtivaCobrancaExecucaoFiscalMovimentoMap()
        {
            ToTable("DividaAtivaCobrancaExecucaoFiscalMovimento", "dbo");

            HasKey(x => x.DividaAtivaCobrancaExecucaoFiscalMovimentoID);

            Property(x => x.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoPagamentoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.NumeroProcessoJudicial).HasMaxLength(50);

            HasRequired(x => x.ExecucaoFiscal).WithMany(x => x.Movimentos).HasForeignKey(x => x.DividaAtivaCobrancaExecucaoFiscalID);
            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioID);
            HasOptional(x => x.OrgaoJulgador).WithMany().HasForeignKey(x => x.OrgaoJulgadorID);
            HasOptional(x => x.DocumentoPeticao).WithMany().HasForeignKey(x => x.ProcessoAdmDocumentoPeticaoID);
        }
    }
}