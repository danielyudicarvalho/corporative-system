namespace Application.Logic.RecuperacaoCredito
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito;
    using global::AutoMapper;
    using Interfaces.Modules.RecuperacaoCredito;
    using System;
    using ViewModel.RecuperacaoCredito.Visualizar;
    using System.Collections.Generic;
    using Application.ViewModel.RecuperacaoCredito.Manutencao;
    using Application.ViewModel.DividaAtiva.Administrativa.RecuperacaoCredito;

    public partial class RecuperacaoCreditoApplication : BaseApplication<RecuperacaoCredito>, IRecuperacaoCreditoApplication
    {
        private readonly IRecuperacaoCreditoRepository repository;
        private readonly IRecuperacaoCreditoCalendarioRepository _calendarioRepository;
        private readonly IRecuperacaoCreditoService _service;
        private readonly IDividaRecuperacaoCreditoService _dividaRecuperacaoCreditoService;
        private readonly IParcelamentoRecuperacaoCreditoService _parcelamentoRecuperacaoCreditoService;
        private readonly ICancelarRecuperacaoCreditoService _cancelarRecuperacaoCreditoService;
        private readonly IGerarBoletoResidualRecuperacaoCreditoService _gerarBoletoResidualRecuperacaoCreditoService;

        public RecuperacaoCreditoApplication(IRecuperacaoCreditoService service, IDividaRecuperacaoCreditoService dividaRecuperacaoCreditoService,
            IRecuperacaoCreditoCalendarioRepository calendarioRepository, IParcelamentoRecuperacaoCreditoService parcelamentoRecuperacaoCreditoService,
            ICancelarRecuperacaoCreditoService cancelarRecuperacaoCreditoService, IGerarBoletoResidualRecuperacaoCreditoService gerarBoletoResidualRecuperacaoCreditoService, IRecuperacaoCreditoRepository repository)
        {
            _service = service;
            _dividaRecuperacaoCreditoService = dividaRecuperacaoCreditoService;
            _calendarioRepository = calendarioRepository;
            _parcelamentoRecuperacaoCreditoService = parcelamentoRecuperacaoCreditoService;
            _cancelarRecuperacaoCreditoService = cancelarRecuperacaoCreditoService;
            _gerarBoletoResidualRecuperacaoCreditoService = gerarBoletoResidualRecuperacaoCreditoService;
            this.repository = repository;
        }

        public int ObterQuantidadeMaximaParcelamento()
        {
            return _service.ObterQuantidadeMaximaParcelamento();
        }

        public void VerificaSePossuiCalendarioVigente()
        {
            Entidade = _service.VerificaSePossuiCalendarioVigente();
        }

        public void AtualizarSituacao(Action<int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado)
        {
            _service.AtualizarSituacao(atualizacao, fimAtualizacao, usuarioLogado);
        }

        public void AtualizarPagamentoPorRetornoBancario(Action<int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado)
        {
            _service.AtualizarPagamentoPorRetornoBancario(atualizacao, fimAtualizacao, usuarioLogado);
        }

        public void InserirAnuidadeProfissionalEmpresaAposQuitacao(Action<int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado)
        {
            _service.InserirAnuidadeProfissionalEmpresaAposQuitacao(atualizacao, fimAtualizacao, usuarioLogado);
        }
        public VisualizarRecuperacaoCreditoViewModel ObterParaVisualizarVerificandoSePodeAcessarInformacao(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaVisualizarVerificandoSePodeAcessarInformacao(recuperacaoCreditoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarRecuperacaoCreditoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.UsuarioLogado = usuarioLogado;
            return viewModel;
        }

        public VisualizarRecuperacaoCreditoViewModel GerarBoletoPorParcela(int recuperacaoCreditoID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            Entidade = _parcelamentoRecuperacaoCreditoService.GerarBoletoPorParcela(recuperacaoCreditoID, numeroParcela, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarRecuperacaoCreditoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarRecuperacaoCreditoViewModel GerarBoletoResidual(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _gerarBoletoResidualRecuperacaoCreditoService.GerarBoletoResidual(recuperacaoCreditoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarRecuperacaoCreditoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Gerar2BoletoResidualViewModel Gerar2ViaBoletoResidual(Gerar2BoletoResidualViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _gerarBoletoResidualRecuperacaoCreditoService.Gerar2ViaBoletoResidual(viewModel.RecuperacaoCreditoAnuidadeID,viewModel.DataVencimentoBoleto ?? DateTime.MinValue, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public VisualizarRecuperacaoCreditoViewModel BaixarParcelaManual(int recuperacaoCreditoID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.BaixarParcelaManual(recuperacaoCreditoID, numeroParcela, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarRecuperacaoCreditoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarRecuperacaoCreditoViewModel EncaminharParaDividaAtiva(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.EncaminharParaDividaAtiva(recuperacaoCreditoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarRecuperacaoCreditoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarRecuperacaoCreditoViewModel AtivarAposEncaminharParaDividaAtiva(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AtivarAposEncaminharParaDividaAtiva(recuperacaoCreditoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarRecuperacaoCreditoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public IList<ResultadoConsultaRecuperacaoCreditoViewModel> ObterTodasComSituacaoEncaminharParaDividaAtiva()
        {
            return Mapper.Map<List<ResultadoConsultaRecuperacaoCreditoViewModel>>(repository.ObterTodasComSituacaoEncaminharParaDividaAtiva());
        }

        public GearProcessoDividaAtivaRCViewModel ObterPorIDParaGerarDividaAtiva(int id, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaVisualizarVerificandoSePodeAcessarInformacao(id, usuarioLogado);
            var viewModel = Mapper.Map<GearProcessoDividaAtivaRCViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }


        public VisualizarRecuperacaoCreditoViewModel Cancelar(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _cancelarRecuperacaoCreditoService.Cancelar(recuperacaoCreditoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarRecuperacaoCreditoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}