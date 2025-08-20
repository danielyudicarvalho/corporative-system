namespace Application.Logic.DividaAtiva.Administrativa
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.Administrativa.Cobranca;
    using global::AutoMapper;
    using Interfaces.Modules.DividaAtiva.Administrativa;
    using System;
    using ViewModel.DividaAtiva;
    using ViewModel.DividaAtiva.Administrativa;
    using ViewModel.DividaAtiva.Visualizar;
    public partial class DividaAtivaAdmApplication : BaseApplication<DividaAtiva>, IDividaAtivaAdmApplication
    {
        private readonly IDividaAtivaAdmService _service;
        private readonly IDividaAtivaMemoriaCalculoService _memoriaCalculoService;
        private readonly ICartaCobrancaDividaAtivaService _gerarCartaCobrancaService;
        private readonly ICertidaoDividaAtivaAdmService _certidaoDividaAtivaAdmService;
        private readonly IProtestoDividaAtivaAdmService _protestoDividaAtivaAdmService;
        private readonly IBoletoCobrancaDividaAtivaAdmService _boletoCobrancaDividaAtivaAdmService;
        private readonly ICADINDividaAtivaAdmService _cadinDividaAtivaAdmService;
        private readonly IGerar2ViaBoletoDividaAtivaAdmService _gerar2ViaBoletoDividaAtivaAdmService;
        private readonly IAtualizarSituacaoDividaAtivaAdmService _atualizarSituacaoDividaAtivaAdmService;
        private readonly IAlterarDataTermoInicialDividaAtivaAdmService alterarDataTermoInicialService;
        private readonly INotificacaoInscricaoDividaAtivaService notificacaoInscricaoService;
        private readonly ITermoInscricaoDividaAtivaService termoInscricaoService;
        public DividaAtivaAdmApplication(IDividaAtivaAdmService service, IDividaAtivaMemoriaCalculoService memoriaCalculoService, ICartaCobrancaDividaAtivaService gerarCartaCobrancaService,
            ICertidaoDividaAtivaAdmService certidaoDividaAtivaAdmService, IProtestoDividaAtivaAdmService protestoDividaAtivaAdmService, IBoletoCobrancaDividaAtivaAdmService boletoCobrancaDividaAtivaAdmService,
             ICADINDividaAtivaAdmService cadinDividaAtivaAdmService, IGerar2ViaBoletoDividaAtivaAdmService gerar2ViaBoletoDividaAtivaAdmService, IAtualizarSituacaoDividaAtivaAdmService atualizarSituacaoDividaAtivaAdmService, IAlterarDataTermoInicialDividaAtivaAdmService alterarDataTermoInicialService, INotificacaoInscricaoDividaAtivaService notificacaoInscricaoService, ITermoInscricaoDividaAtivaService termoInscricaoService)
        {
            _service = service;
            _memoriaCalculoService = memoriaCalculoService;
            _certidaoDividaAtivaAdmService = certidaoDividaAtivaAdmService;
            _protestoDividaAtivaAdmService = protestoDividaAtivaAdmService;
            _boletoCobrancaDividaAtivaAdmService = boletoCobrancaDividaAtivaAdmService;
            _cadinDividaAtivaAdmService = cadinDividaAtivaAdmService;
            _gerar2ViaBoletoDividaAtivaAdmService = gerar2ViaBoletoDividaAtivaAdmService;
            _gerarCartaCobrancaService = gerarCartaCobrancaService;
            _atualizarSituacaoDividaAtivaAdmService = atualizarSituacaoDividaAtivaAdmService;
            this.alterarDataTermoInicialService = alterarDataTermoInicialService;
            this.notificacaoInscricaoService = notificacaoInscricaoService;
            this.termoInscricaoService = termoInscricaoService;
        }

        public VisualizarDividaAtivaViewModel ObterParaVisualizarVerificandoSePodeAcessarInformacao(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaVisualizarVerificandoSePodeAcessarInformacao(dividaAtivaID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarDividaAtivaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AtualizarSituacaoDividaAtivaViewModel AtualizarSituacaoManual(AtualizarSituacaoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AtualizarSituacao(Mapper.Map<DividaAtiva>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarDividaAtivaMemoriaCalculoViewModel ObterMemoriaCalculoValorAtualizadoCobranca(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            var viewModel = new VisualizarDividaAtivaMemoriaCalculoViewModel();
            Entidade = _service.ObterParaVisualizarVerificandoSePodeAcessarInformacao(dividaAtivaID, usuarioLogado);

            if (Entidade.EhValido)
            {
                var memoria = _memoriaCalculoService.GerarMemoriaCalculoParaPagamento(Entidade, usuarioLogado);
                viewModel.Memorias.Add(Mapper.Map<DividaAtivaMemoriaCalculoViewModel>(memoria));
                viewModel.AdicionarMensagens(memoria.ObterMensagens());
                return viewModel;
            }

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = false;
            return viewModel;
        }

        public void AtualizarSituacaoAutomatica(Action<DividaAtiva, int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado)
        {
            _atualizarSituacaoDividaAtivaAdmService.AtualizarSituacao(atualizacao, fimAtualizacao, usuarioLogado);
        }
        public AlterarDataTermoInicialViewModel AlterarDataTermoInicial(AlterarDataTermoInicialViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = alterarDataTermoInicialService.AlterarDataTermoInicial(viewModel.DividaAtivaID,
                viewModel.Descricao, viewModel.DataTermoInicial ?? DateTime.MinValue, viewModel.DataInicioJuros ?? DateTime.MinValue, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;

        }
        private VisualizarDividaAtivaMemoriaCalculoViewModel ObterMemoriaCalculoAIValorAtualizadoCobranca(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var viewModel = new VisualizarDividaAtivaMemoriaCalculoViewModel();
            var memorida = _memoriaCalculoService.GerarMemoriaCalculoProcessoAI(dividaAtiva, usuarioLogado);
            viewModel.Memorias.Add(Mapper.Map<DividaAtivaMemoriaCalculoViewModel>(memorida));
            viewModel.AdicionarMensagens(memorida.ObterMensagens());
            return viewModel;
        }
        private VisualizarDividaAtivaMemoriaCalculoViewModel ObterMemoriaCalculoAnuidadeValorAtualizadoCobranca(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var viewModel = new VisualizarDividaAtivaMemoriaCalculoViewModel();
            foreach (var anuidade in dividaAtiva.Anuidades)
            {
                var memoria = _memoriaCalculoService.GerarMemoriaCalculoProcessoAnuidade(dividaAtiva, anuidade, usuarioLogado);
                if (memoria.EhValido)
                    viewModel.Memorias.Add(Mapper.Map<DividaAtivaMemoriaCalculoViewModel>(memoria));
                else
                {
                    viewModel.EhValido = false;
                    viewModel.AdicionarMensagens(memoria.ObterMensagens());
                    return viewModel;
                }
            }

            return viewModel;
        }
        private VisualizarDividaAtivaMemoriaCalculoViewModel ObterMemoriaCalculoTermoRescindidoValorAtualizadoCobranca(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var viewModel = new VisualizarDividaAtivaMemoriaCalculoViewModel();
            var memorida = _memoriaCalculoService.GerarMemoriaCalculoTermoRescindido(dividaAtiva, usuarioLogado);
            viewModel.Memorias.Add(Mapper.Map<DividaAtivaMemoriaCalculoViewModel>(memorida));
            viewModel.AdicionarMensagens(memorida.ObterMensagens());
            return viewModel;
        }        
    }
}