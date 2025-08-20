namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.Arquivo;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Application.Interfaces.Modules.Diaria;
    using Application.Interfaces.Modules.Diaria.AlcadaAprovacao;
    using Application.Interfaces.Modules.Diaria.Autorizacao;
    using Application.Interfaces.Modules.Diaria.Cotacao;
    using Application.Interfaces.Modules.Diaria.DeslocamentoTerrestre;
    using Application.Interfaces.Modules.Diaria.DevolucaoValor;
    using Application.Interfaces.Modules.Diaria.Manutencao.Cotacao;
    using Application.Interfaces.Modules.Diaria.Manutencao.Financeiro;
    using Application.Interfaces.Modules.Diaria.Manutencao.Solicitacao;
    using Application.Interfaces.Modules.Diaria.Reembolso;
    using Application.Interfaces.Modules.Diaria.Solicitacao;
    using Application.Interfaces.Modules.Reuniao.Agenda;
    using Application.ViewModel.Diaria.Solicitacao;
    using Application.ViewModel.Diaria.Solicitacao.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController : BaseController
    {
        private const string Controller = "DiariaSolicitacao";
        private readonly IConsultaDiariaSolicitacaoApplication _consultaApp;
        private readonly IDiariaSolicitacaoApplication _diariaSolicitacaoApp;
        private readonly IPessoaFisicaApplication _pessoaFisicaApp;
        private readonly IMunicipioApplication _municipioApp;
        private readonly IDiariaDeslocamentoTerrestreApplication _diariaDeslocamentoTerrestreApp;
        private readonly IAgendaReuniaoApplication _agendaReuniaoApp;
        private readonly IDiariaAlcadaAprovacaoApplication _alcadaAprovacaoApp;
        private readonly IConsultaDiariaAprovacaoApplication _consultaAprovacaoApp;
        private readonly IDiariaMotivoApplication _diariaMotivoApp;
        private readonly IUsuarioApplication _usuarioApp;
        private readonly IConsultaDiariaAutorizacaoApplication _consultaDiariaAutorizacaoApp;
        private readonly IDiariaAutorizadorApplication _autorizadorApp;
        private readonly IDiariaDevolucaoValorApplication _devolucaoValorApp;
        private readonly IConsultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApplication _consultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApp;
        private readonly IConsultaDiariaBloqueioBeneficiarioApplication _consultaDiariaBloqueioBeneficiarioApp;
        private readonly IConsultaDiariaDesbloqueioBeneficiarioApplication _consultaDiariaDesbloqueioBeneficiarioApp;
        private readonly IConsultaDiariaGestaoFinanceiroApplication _consultaDiariaGestaoFinanceiroApp;
        private readonly IConsultaDiariaGestaoCotacaoPassagensApplication _consultaDiariaGestaoCotacaoPassagensApp;
        private readonly IAnexoApplication _anexoApp;
        private readonly IDiariaCotacaoPassagemApplication _cotacaoPassagemApp;
        private readonly IConsultaCotacaoAguardandoAutorizacaoApplication _consultaCotacaoAguardandoAutorizacaoApp;
        private readonly IDiariaReembolsoApplication _reembolsoApp;
        private readonly IConsultaDiariaAutorizacaoReembolsoApplication _consultaDiariaAutorizacaoReembolsoApp;
        private readonly IConsultaDemonstrativoDiariaSolicitacaoApplication _consultaDemonstrativoApp;
        private readonly IDiariaDocumentoApplication diariaDocumentoApp;

        public DiariaSolicitacaoController(IConsultaDiariaSolicitacaoApplication consultaApp, IDiariaSolicitacaoApplication diariaSolicitacaoApp, IPessoaFisicaApplication pessoaFisicaApp,
            IMunicipioApplication municipioApp, IDiariaDeslocamentoTerrestreApplication diariaDeslocamentoTerrestreApp, IAgendaReuniaoApplication agendaReuniaoApp,
            IDiariaAlcadaAprovacaoApplication alcadaAprovacaoApp, IConsultaDiariaAprovacaoApplication consultaAprovacaoApp, IDiariaMotivoApplication diariaMotivoApp,
            IUsuarioApplication usuarioApp, IConsultaDiariaAutorizacaoApplication consultaDiariaAutorizacaoApp,
            IDiariaAutorizadorApplication autorizadorApp, IDiariaDevolucaoValorApplication devolucaoValorApp,
            IConsultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApplication consultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApp,
            IConsultaDiariaBloqueioBeneficiarioApplication consultaDiariaBloqueioBeneficiarioApp, IConsultaDiariaGestaoFinanceiroApplication consultaDiariaGestaoFinanceiroApp,
            IConsultaDiariaDesbloqueioBeneficiarioApplication consultaDiariaDesbloqueioBeneficiarioApp, IAnexoApplication anexoApp,
            IConsultaDiariaGestaoCotacaoPassagensApplication consultaDiariaGestaoCotacaoPassagensApp, IDiariaCotacaoPassagemApplication cotacaoPassagemApp,
            IConsultaCotacaoAguardandoAutorizacaoApplication consultaCotacaoAguardandoAutorizacaoApp, IDiariaReembolsoApplication reembolsoApp,
            IConsultaDiariaAutorizacaoReembolsoApplication consultaDiariaAutorizacaoReembolsoApp, IConsultaDemonstrativoDiariaSolicitacaoApplication consultaDemonstrativoApp, IDiariaDocumentoApplication diariaDocumentoApp)
        {
            _consultaApp = consultaApp;
            _diariaSolicitacaoApp = diariaSolicitacaoApp;
            _pessoaFisicaApp = pessoaFisicaApp;
            _municipioApp = municipioApp;
            _diariaDeslocamentoTerrestreApp = diariaDeslocamentoTerrestreApp;
            _agendaReuniaoApp = agendaReuniaoApp;
            _alcadaAprovacaoApp = alcadaAprovacaoApp;
            _consultaAprovacaoApp = consultaAprovacaoApp;
            _diariaMotivoApp = diariaMotivoApp;
            _usuarioApp = usuarioApp;
            _consultaDiariaAutorizacaoApp = consultaDiariaAutorizacaoApp;
            _autorizadorApp = autorizadorApp;
            _devolucaoValorApp = devolucaoValorApp;
            _consultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApp = consultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApp;
            _consultaDiariaBloqueioBeneficiarioApp = consultaDiariaBloqueioBeneficiarioApp;
            _consultaDiariaDesbloqueioBeneficiarioApp = consultaDiariaDesbloqueioBeneficiarioApp;
            _anexoApp = anexoApp;
            _consultaDiariaGestaoCotacaoPassagensApp = consultaDiariaGestaoCotacaoPassagensApp;
            _consultaDiariaGestaoFinanceiroApp = consultaDiariaGestaoFinanceiroApp;
            _cotacaoPassagemApp = cotacaoPassagemApp;
            _consultaCotacaoAguardandoAutorizacaoApp = consultaCotacaoAguardandoAutorizacaoApp;
            _reembolsoApp = reembolsoApp;
            _consultaDiariaAutorizacaoReembolsoApp = consultaDiariaAutorizacaoReembolsoApp;
            _consultaDemonstrativoApp = consultaDemonstrativoApp;
            this.diariaDocumentoApp = diariaDocumentoApp;
        }

        [ChildActionOnly, PermissaoAcesso("Inserir", Controller)]
        public PartialViewResult MenuAssistentePassos(int id, EPassoDiariaSolicitacao passo)
        {
            var viewModel = _diariaSolicitacaoApp.ObterPassosParaMenu(id);
            viewModel.PassoAtual = passo;
            return PartialView("~/Views/Diaria/Solicitacao/Passo/_MenuPassos.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", Controller)]
        public ActionResult Visualizar(Guid id, string urlRetorno, EAbaPainelVisualizacaoDiaria? abaAtiva)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _diariaSolicitacaoApp.ObterParaVisualizar(id);
            if (viewModel == null) return RedirectToAction("Index");

            viewModel.UrlRetorno = urlRetorno;
            return View("~/Views/Diaria/Solicitacao/Visualizar/Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModel, abaAtiva ?? EAbaPainelVisualizacaoDiaria.Histórico));
        }

        [PermissaoAcesso("Visualizar", Controller)]
        public PartialViewResult CarregarDocumentoVisualizacao(Guid id)
        {
            return PartialView("~/Views/Cadastro/Componentes/Anexo/_AbaDocumentoCarregamento.cshtml", _anexoApp.ObterSumarioPorArquivoID(id));
        }

        [HttpPost, PermissaoAcesso("Cancelar", Controller)]
        public ActionResult Cancelar(CancelarDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizar = _diariaSolicitacaoApp.Cancelar(viewModel, UsuarioLogado);
            if (!viewModelVisualizar.EhValido) return AlertErro(viewModelVisualizar.ObterMensagens());

            EmiteMensagem(viewModelVisualizar.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModelVisualizar, EAbaPainelVisualizacaoDiaria.Histórico));
        }

        private VisualizarDiariaSolicitacaoViewModel ConfigurarViewModelVisualizacao(VisualizarDiariaSolicitacaoViewModel viewModel, EAbaPainelVisualizacaoDiaria abaAtiva)
        {
            viewModel.AbaAtivaPainelVisualizacao = abaAtiva;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("DiariaPrestacaoConta"));
            return viewModel;
        }
        private RedirectToRouteResult RedirecionarParaIndex()
        {
            return UsuarioLogado.TemPermissao("Index", Controller) ? RedirectToAction("Index") : RedirectToAction("IndexBeneficiario");
        }
    }
}