namespace Domain.Logic.Interfaces.Repository.Modules.Processo
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Processo.Administrativo;
    using ConstantTypes.Processo.AutoInfracao;
    using Entities.Processo;
    using System.Linq;

    public interface IProcessoMotivoRepository : IBaseRepositorio<ProcessoMotivo>
    {
        IQueryable<ProcessoMotivo> ObterAtivosPorAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo acao);
        IQueryable<ProcessoMotivo> ObterAtivosPorSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao situacao);
        IQueryable<ProcessoMotivo> ObteterUtilizadosPorSituacaoProcessoAdm(ESituacaoProcessoAdministrativo situacao);
        IQueryable<ProcessoMotivo> ObterAtivosPorSituacaoRelatoJulgamento(ESituacaoPenalidadeComSituacaoRelato situacao);
        IQueryable<ProcessoMotivo> ObterAtivosPorAcaoDividaAtivaExecucaoFiscal(EAcaoDividaAtivaCobrancaExecucaoFiscal acao);
        IQueryable<ProcessoMotivo> ObterAtivosPorSituacaoDividaAtivaAdm(ESituacaoDividaAtiva situacao);
        object ObterAtivosPorAcaoProcessoAutoInfracao(EAcaoProcessoAutoInfracao acao);
    }
}