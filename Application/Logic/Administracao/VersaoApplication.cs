namespace Application.Logic.Administracao
{
    using System.Linq;
    using Domain.Logic.Entities;
    using System.Collections.Generic;
    using Architecture;
    using Interfaces.Modules.Administracao;
    using ViewModel.Administracao.Versao;
    using global::AutoMapper;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Service.Modules.Administracao;
    public class VersaoApplication : BaseApplication<Versao>, IVersaoApplication
    {
        private readonly IVersaoRepository _repository;
        private readonly IVersaoService _service;

        public VersaoApplication(IVersaoRepository repository, IVersaoService service)
        {
            _repository = repository;
            _service = service;
        }

        public IEnumerable<VisualizarVersaoViewModel> ObterVersoesPorTipo(ETipoVersao tipoVersao)
        {
            return Mapper.Map<IEnumerable<VisualizarVersaoViewModel>>(_repository.ObterVersoesPorTipo(tipoVersao));
        }

        public IEnumerable<Select2> ObterVersoesPorTipoSelect2(ETipoVersao tipoVersao)
        {
            return _repository.ObterVersoesPorTipo(tipoVersao).AsEnumerable().Select(x => new Select2(x.VersaoID, x.NomeEDescricao())).OrderByDescending(t => t.id);
        }

        public VisualizarVersaoViewModel ObterUltimaVersaoAtivaPorTipo(ETipoVersao tipoVersao)
        {
            return Mapper.Map<VisualizarVersaoViewModel>(_repository.ObterUltimaVersaoAtivaPorTipo(tipoVersao));
        }

        public VisualizarVersaoViewModel ObterPorID(int versaoID)
        {
            return Mapper.Map<VisualizarVersaoViewModel>(_repository.ObterPorID(versaoID));
        }

        public bool ExisteVersaoAtivaDoSistema()
        {
            return _repository.ExisteVersaoAtivaDoSistema();
        }

        public bool AplicativoPodeTransmitir(string versao)
        {
            return _service.AplicativoPodeTransmitir(versao);
        }

        public bool AplicativoPodeSincronizar(string versao)
        {
            return _service.AplicativoPodeSincronizar(versao);
        }
    }
}
