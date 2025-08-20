namespace Mapping.Logic.Modules.DividaAtiva.Executiva
{
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaCobrancaExecucaoFiscalMap : EntityTypeConfiguration<DividaAtivaCobrancaExecucaoFiscal>
    {
        public DividaAtivaCobrancaExecucaoFiscalMap()
        {
            HasKey(t => t.DividaAtivaCobrancaExecucaoFiscalID);

            Property(t => t.NumeroProcessoJudicial).IsOptional().HasMaxLength(50);
            Property(x => x.TipoProcessoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DividaAtivaCobrancaExecucaoFiscal", "dbo");

            Ignore(x => x.Justificativa);

            HasRequired(t => t.DividaAtivaCobranca).WithOptional(t => t.ExecucaoFiscal);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(t => t.OrgaoJulgador).WithMany().HasForeignKey(t => t.OrgaoJulgadorID);
            HasOptional(x => x.MemoriaCalculo).WithMany().HasForeignKey(x => x.DividaAtivaMemoriaCalculoID);
            HasOptional(x => x.ProcessoAdministrativo).WithMany().HasForeignKey(x => x.ProcessoAdministrativoID);
            HasOptional(x => x.DocumentoPeticao).WithMany().HasForeignKey(x => x.ProcessoAdmDocumentoPeticaoID);
            HasOptional(x => x.UltimaMemoriaCalculoPagamento).WithMany().HasForeignKey(x => x.UltimaMemoriaCalculoPagamentoID);
            HasOptional(x => x.UltimoTermoConfissao).WithMany().HasForeignKey(x => x.UltimoDividaAtivaTermoConfissaoID);
        }
    }
}