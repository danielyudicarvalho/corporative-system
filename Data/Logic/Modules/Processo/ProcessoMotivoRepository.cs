namespace Data.Logic.Modules.Processo
{
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Processo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo;
    using System.Linq;

    public class ProcessoMotivoRepository : BaseRepositorio<ProcessoMotivo, ECreaContext>, IProcessoMotivoRepository
    {
        public IQueryable<ProcessoMotivo> ObterAtivosPorAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo acao)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO
                && x.AcoesProcessoAdm.Any(a => (EAcaoProcessoAdministrativo)a.ValorID == acao)
                && !x.SituacoesPenalidadeJulgamento.Any()
                && !x.SituacoesProcessoAI.Any()
                && !x.AcoesDividaAtivaCobrancaExecucaoFiscal.Any()
                && !x.SituacoesDividaAtivaAdm.Any()).OrderBy(m=> m.Descricao);
        }

        public IQueryable<ProcessoMotivo> ObterAtivosPorSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao situacao)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.SituacoesProcessoAI.Any(s => (ESituacaoProcessoAutoInfracao)s.ValorID == situacao)).OrderBy(m => m.Descricao);
        }

        public IQueryable<ProcessoMotivo> ObteterUtilizadosPorSituacaoProcessoAdm(ESituacaoProcessoAdministrativo situacao)
        {
            var parmetro  = situacao.ToInt32();

            return context.ProcessoMotivo.SqlQuery($"SELECT DISTINCT pm.* FROM dbo.ProcessoMotivo pm JOIN dbo.ProcessoAdministrativo a ON a.ProcessoMotivoID = pm.ProcessoMotivoID WHERE a.SituacaoValorID = {parmetro}").ToList().AsQueryable();
        }

        public IQueryable<ProcessoMotivo> ObterAtivosPorSituacaoRelatoJulgamento(ESituacaoPenalidadeComSituacaoRelato situacao)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.SituacoesPenalidadeJulgamento.Any(s => (ESituacaoPenalidadeComSituacaoRelato)s.ValorID == situacao)).OrderBy(m => m.Descricao);
        }

        public IQueryable<ProcessoMotivo> ObterAtivosPorAcaoDividaAtivaExecucaoFiscal(EAcaoDividaAtivaCobrancaExecucaoFiscal acao)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.AcoesDividaAtivaCobrancaExecucaoFiscal.Any(a => (EAcaoDividaAtivaCobrancaExecucaoFiscal)a.ValorID == acao)).OrderBy(m => m.Descricao);
        }

        public IQueryable<ProcessoMotivo> ObterAtivosPorSituacaoDividaAtivaAdm(ESituacaoDividaAtiva situacao)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.SituacoesDividaAtivaAdm.Any(s => (ESituacaoDividaAtiva)s.ValorID == situacao)).OrderBy(m => m.Descricao);
        }

        public object ObterAtivosPorAcaoProcessoAutoInfracao(EAcaoProcessoAutoInfracao acao)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.AcoesProcessoAI.Any(s => (EAcaoProcessoAutoInfracao)s.ValorID == acao)).OrderBy(m => m.Descricao);
        }

      
    }
}