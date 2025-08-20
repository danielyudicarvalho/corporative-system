namespace Application.Logic.Reuniao.Pauta
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Pauta;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Pauta;
    using global::AutoMapper;
    using Interfaces.Modules.Reuniao.Pauta;
    using System.Collections.Generic;
    using ViewModel.Reuniao.Pauta.Configurador;
    using ViewModel.Reuniao.Pauta.Configurador.Visualizar;

    public class ReuniaoConfiguradorPautaApplication : BaseApplication<ReuniaoConfiguradorPauta>, IReuniaoConfiguradorPautaApplication
    {
        private readonly IReuniaoConfiguradorPautaRepository _repository;
        private readonly IReuniaoConfiguradorPautaService _service;

        public ReuniaoConfiguradorPautaApplication(IReuniaoConfiguradorPautaRepository repository, IReuniaoConfiguradorPautaService service)
        {
            _repository = repository;
            _service = service;
        }

        public int? ObterMaiorSequenciaPorFinalidade(EFinalidadeReuniao finalidadeValorID, int? reuniaoConfiguradorPautaPaiID)
        {
            return _repository.ObterMaiorSequenciaPorFinalidade(finalidadeValorID, reuniaoConfiguradorPautaPaiID);
        }

        public VisualizarReuniaoConfiguradorPautaFinalidadeViewModel Inserir(InserirOuEditarReuniaoConfiguradorPautaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(viewModel.FinalidadeValorID ?? 0, viewModel.Descricao, viewModel.Sequencia ?? 0, viewModel.DeveHaverVotacao == EBoleano.SIM, viewModel.TipoVotacaoValorID, viewModel.ReuniaoConfiguradorPautaPaiID, usuarioLogado);

            var viewModelVisualizar = new VisualizarReuniaoConfiguradorPautaFinalidadeViewModel { Configuradores = Mapper.Map<List<VisualizarReuniaoConfiguradorPautaViewModel>>(_repository.ObterPaisAtivosPorFinalidade(Entidade.FinalidadeValorID)) };
            viewModelVisualizar.AdicionarMensagens(Entidade.ObterMensagens());
            viewModelVisualizar.EhValido = Entidade.EhValido;
            return viewModelVisualizar;
        }

        public InserirOuEditarReuniaoConfiguradorPautaViewModel ObterParaEditar(int reuniaoConfiguradorPautaID)
        {
            Entidade = _service.ObterParaEditar(reuniaoConfiguradorPautaID);

            var viewModel = Mapper.Map<InserirOuEditarReuniaoConfiguradorPautaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoConfiguradorPautaFinalidadeViewModel Editar(InserirOuEditarReuniaoConfiguradorPautaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Editar(viewModel.ReuniaoConfiguradorPautaID, viewModel.Descricao, viewModel.Sequencia ?? 0, viewModel.DeveHaverVotacao == EBoleano.SIM, viewModel.TipoVotacaoValorID, usuarioLogado);

            var viewModelVisualizar = new VisualizarReuniaoConfiguradorPautaFinalidadeViewModel { Configuradores = Mapper.Map<List<VisualizarReuniaoConfiguradorPautaViewModel>>(_repository.ObterPaisAtivosPorFinalidade(Entidade.FinalidadeValorID)) };
            viewModelVisualizar.AdicionarMensagens(Entidade.ObterMensagens());
            viewModelVisualizar.EhValido = Entidade.EhValido;
            return viewModelVisualizar;
        }

        public VisualizarReuniaoConfiguradorPautaFinalidadeViewModel ObterParaVisualizar(EFinalidadeReuniao finalidadeValorID)
        {
            var viewModel = new VisualizarReuniaoConfiguradorPautaFinalidadeViewModel
            {
                FinalidadeValorID = finalidadeValorID,
                Configuradores = Mapper.Map<List<VisualizarReuniaoConfiguradorPautaViewModel>>(_repository.ObterPaisAtivosPorFinalidade(finalidadeValorID))
            };
            return viewModel;
        }

        public VisualizarReuniaoConfiguradorPautaFinalidadeViewModel Cancelar(int reuniaoConfiguradorPautaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(reuniaoConfiguradorPautaID, usuarioLogado);

            var viewModel = new VisualizarReuniaoConfiguradorPautaFinalidadeViewModel { Configuradores = Mapper.Map<List<VisualizarReuniaoConfiguradorPautaViewModel>>(_repository.ObterPaisAtivosPorFinalidade(Entidade.FinalidadeValorID)) };
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public void ObterPorID(int reuniaoConfiguradorPautaID)
        {
            Entidade = _repository.ObterPorID(reuniaoConfiguradorPautaID);
        }
    }
}