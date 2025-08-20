namespace Application.Interfaces.Modules.Processo
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Processo;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo;

    public interface IProcessoMotivoApplication : IBaseApplication<ProcessoMotivo>
    {
        List<ProcessoMotivoViewModel> ObterAtivosPorAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo acao);
        List<ProcessoMotivoViewModel> ObterAtivosPorSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao situacao);
        List<ProcessoMotivoViewModel> ObterAtivosPorSituacaoRelatoJulgamento(ESituacaoPenalidadeComSituacaoRelato situacao);
        List<ProcessoMotivoViewModel> ObterAtivosPorAcaoDividaAtivaExecucaoFiscal(EAcaoDividaAtivaCobrancaExecucaoFiscal acao);
        ProcessoMotivoViewModel ObterPorID(int processoMotivoID);
        List<ProcessoMotivoViewModel> ObterAtivosPorSituacaoDividaAtivaAdm(ESituacaoDividaAtiva situacao);
        List<ProcessoMotivoViewModel> ObterAtivosPorAcaoProcessoAutoInfracao(EAcaoProcessoAutoInfracao acao);
        IList<Select2> ObteterUtilizadosPorSituacaoProcessoAdm(ESituacaoProcessoAdministrativo situacao);
    }
}