namespace Application.Logic.Processo.AutoInfracao
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.AutoInfracao;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.AutoInfracao;

    public class ProcessoAIInstanciaJulgadoraApplication : BaseApplication<ProcessoAIInstanciaJulgadora>, IProcessoAIInstanciaJulgadoraApplication
    {
        private readonly IProcessoAIInstanciaJulgadoraRepository _repository;

        public ProcessoAIInstanciaJulgadoraApplication(IProcessoAIInstanciaJulgadoraRepository repository)
        {
            _repository = repository;
        }

        public List<ProcessoAIInstanciaJulgadoraViewModel> ObterTodasAtivas()
        {
            return Mapper.Map<List<ProcessoAIInstanciaJulgadoraViewModel>>(_repository.ObterTodasAtivas());
        }

        public List<ProcessoAIInstanciaJulgadoraViewModel> ObterTodasAtivasExcetoCONFEA()
        {
            return Mapper.Map<List<ProcessoAIInstanciaJulgadoraViewModel>>(_repository.ObterTodasAtivasExcetoCONFEA());
        }

        public List<ProcessoAIInstanciaJulgadoraViewModel> ObterTodasAtivasPorTipoInstanciaJulgadora(ETipoInstanciaJulgadora tipoInstanciaJulgadora)
        {
            return Mapper.Map<List<ProcessoAIInstanciaJulgadoraViewModel>>(_repository.ObterTodasAtivasPorTipoInstanciaJulgadora(tipoInstanciaJulgadora));
        }

        public List<ProcessoAIInstanciaJulgadoraViewModel> ObterTodasAtivasPorNivel(ENivelInstanciaProcesso nivelInstancia)
        {
            return Mapper.Map<List<ProcessoAIInstanciaJulgadoraViewModel>>(_repository.ObterTodasAtivasPorNivel(nivelInstancia));
        }

        public List<Select2> ObterTodasAtivasPorNivelSelect2(ENivelInstanciaProcesso nivelInstancia)
        {
            return _repository.ObterTodasAtivasPorNivel(nivelInstancia).OrderBy(x => x.Descricao).ToList().Select(x => new Select2 { id = x.ProcessoAIInstanciaJulgadoraID, text = x.SiglaComDescricao }).ToList();
        }

        public List<Select2> ObterTodasAtivasPorNivelQueUsuarioEstaLotadoNaAreaSelect2(ENivelInstanciaProcesso nivelInstancia, UsuarioLogado usuarioLogado)
        {
            return _repository.ObterTodasAtivasPorNivelQueUsuarioEstaLotadoNaArea(nivelInstancia, usuarioLogado.PessoaID).OrderBy(x => x.Descricao).ToList().Select(x => new Select2 { id = x.ProcessoAIInstanciaJulgadoraID, text = x.SiglaComDescricao }).ToList();
        }

        public bool InstanciaJulgadoraEhPlenarioCONFEA(int processoAIInstanciaJulgadoraID)
        {
            return _repository.ObterPorID(processoAIInstanciaJulgadoraID)?.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CONFEA;
        }
    }
}