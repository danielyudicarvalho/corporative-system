namespace Application.Logic.Processo
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Processo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo;

    public class ProcessoMotivoApplication : BaseApplication<ProcessoMotivo>, IProcessoMotivoApplication
    {
        private readonly IProcessoMotivoRepository _repository;

        public ProcessoMotivoApplication(IProcessoMotivoRepository repository)
        {
            _repository = repository;
        }

        public List<ProcessoMotivoViewModel> ObterAtivosPorAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo acao)
        {
            return Mapper.Map<List<ProcessoMotivoViewModel>>(_repository.ObterAtivosPorAcaoProcessoAdministrativo(acao));
        }

        public List<ProcessoMotivoViewModel> ObterAtivosPorSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao situacao)
        {
            return Mapper.Map<List<ProcessoMotivoViewModel>>(_repository.ObterAtivosPorSituacaoProcessoAutoInfracao(situacao));
        }

        public List<ProcessoMotivoViewModel> ObterAtivosPorSituacaoRelatoJulgamento(ESituacaoPenalidadeComSituacaoRelato situacao)
        {
            return Mapper.Map<List<ProcessoMotivoViewModel>>(_repository.ObterAtivosPorSituacaoRelatoJulgamento(situacao));
        }

        public List<ProcessoMotivoViewModel> ObterAtivosPorAcaoDividaAtivaExecucaoFiscal(EAcaoDividaAtivaCobrancaExecucaoFiscal acao)
        {
            return Mapper.Map<List<ProcessoMotivoViewModel>>(_repository.ObterAtivosPorAcaoDividaAtivaExecucaoFiscal(acao));
        }

        public List<ProcessoMotivoViewModel> ObterAtivosPorSituacaoDividaAtivaAdm(ESituacaoDividaAtiva situacao)
        {
            return Mapper.Map<List<ProcessoMotivoViewModel>>(_repository.ObterAtivosPorSituacaoDividaAtivaAdm(situacao));
        }

        public ProcessoMotivoViewModel ObterPorID(int processoMotivoID)
        {
            return Mapper.Map<ProcessoMotivoViewModel>(_repository.ObterPorID(processoMotivoID));
        }

        public List<ProcessoMotivoViewModel> ObterAtivosPorAcaoProcessoAutoInfracao(EAcaoProcessoAutoInfracao acao)
        {
            return Mapper.Map<List<ProcessoMotivoViewModel>>(_repository.ObterAtivosPorAcaoProcessoAutoInfracao(acao));
        }

        public IList<Select2> ObteterUtilizadosPorSituacaoProcessoAdm(ESituacaoProcessoAdministrativo situacao)
        {
            return _repository.ObteterUtilizadosPorSituacaoProcessoAdm(situacao).Select(x => new Select2(x.ProcessoMotivoID,x.Descricao)).ToList();
        }
    }
}