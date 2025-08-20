namespace Mapping.Logic.Modules.Processo
{
    using Domain.Logic.Entities.Processo;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoMotivoMap : EntityTypeConfiguration<ProcessoMotivo>
    {
        public ProcessoMotivoMap()
        {
            HasKey(x => x.ProcessoMotivoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoMotivo", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasMany(t => t.AcoesProcessoAdm).WithMany().Map(m =>
            {
                m.ToTable("ProcessoAdmProcessoMotivo");
                m.MapLeftKey("ProcessoMotivoID");
                m.MapRightKey("AcaoProcessoAdmValorID");
            });
            HasMany(t => t.SituacoesProcessoAI).WithMany().Map(m =>
            {
                m.ToTable("ProcessoAIProcessoMotivo");
                m.MapLeftKey("ProcessoMotivoID");
                m.MapRightKey("SituacaoProcessoAIValorID");
            });
            HasMany(t => t.SituacoesPenalidadeJulgamento).WithMany().Map(m =>
            {
                m.ToTable("ProcessoAIJulgamentoProcessoMotivo");
                m.MapLeftKey("ProcessoMotivoID");
                m.MapRightKey("SituacaoPenalidadeValorID");
            });
            HasMany(t => t.AcoesDividaAtivaCobrancaExecucaoFiscal).WithMany().Map(m =>
            {
                m.ToTable("DividaAtivaCobrancaExecFiscProcessoMotivo");
                m.MapLeftKey("ProcessoMotivoID");
                m.MapRightKey("AcaoDividaAtivaCobrancaExecucaoFiscalValorID");
            });
            HasMany(t => t.SituacoesDividaAtivaAdm).WithMany().Map(m =>
            {
                m.ToTable("DividaAtivaAdmProcessoMotivo");
                m.MapLeftKey("ProcessoMotivoID");
                m.MapRightKey("SituacaoDividaAtivaAdmValorID");
            });
            HasMany(t => t.AcoesProcessoAI).WithMany().Map(m =>
            {
                m.ToTable("ProcessoAIAcaoProcessoMotivo");
                m.MapLeftKey("ProcessoMotivoID");
                m.MapRightKey("AcaoValorID");
            });
        }
    }
}