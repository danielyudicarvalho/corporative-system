namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.Interfaces.Modules.Anuidade.Cobranca;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.Cartorio;
    using Application.Interfaces.Modules.DividaAtiva.Administrativa;
    using Application.Interfaces.Modules.DividaAtiva.Administrativa.Manutencao;
    using Application.Interfaces.Modules.DividaAtiva.MemoriaCalculo;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Application.Interfaces.Modules.Fiscalizacao.Cadastro;
    using Application.Interfaces.Modules.Processo;
    using Application.Interfaces.Modules.Processo.AutoInfracao;
    using Application.Interfaces.Modules.RecuperacaoCredito;
    using Application.Interfaces.Modules.SistemaLegado.Juridico;
    using Application.ViewModel.DividaAtiva;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Application.ViewModel.Relatorios;
    using Architecture;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController : BaseController
    {
        private const string controller = "DividaAtivaAdministrativa";
        private const string dividaAtivaTermoConfissaoController = "DividaAtivaTermoConfissao";
        private const string anuidadeCobrancaController = "AnuidadeCobranca";
        private const string processoAutoInfracaoController = "ProcessoAutoInfracao";
        private const string processoAdministrativoController = "ProcessoAdministrativo";
        private const string dividaAtivaExecutivaController = "DividaAtivaExecutiva";
        private const string processoAdmPostagemController = "ProcessoAdmPostagem";
        private const string livroController = "DividaAtivaLivro";

        private readonly IConsultaDividaAtivaAdministrativaApplication _consultaApp;
        private readonly IDividaAtivaAdmFisicaApplication _dividaAtivaAdmFisicaApp;
        private readonly IDividaAtivaAdmApplication _dividaAtivaAdmApp;
        private readonly IPessoaApplication _pessoaApp;
        private readonly IIrregularidadeFiscalizadaApplication _irregularidadeFiscalizadaApp;
        private readonly ICDASistemaLegadoApplication _cdaSistemaLegadoApp;
        private readonly IBoletoApplication _boletoApp;
        private readonly IAtualizarAndamentoDividaAtivaAdmApplication _atualizarAndamentoDividaAtivaApp;
        private readonly IProcessoMotivoApplication _processoMotivoApp;
        private readonly IGerarProcessoDividaAtivaAnuidadeApplication _gerarProcessoDvAtivaAnuidadeApp;
        private readonly IAnuidadeCobrancaApplication _anuidadeCobrancaApp;
        private readonly IGerarProcessoDividaAtivaAutoInfracaoApplication _gerarProcessoDividaAtivaAutoInfracaoApp;
        private readonly IGerarProcessoDividaAtivaRecuperacaoCreditoApplication _gerarProcessoDividaAtivaRecuperacaoCreditoApp;
        private readonly IConsultaProcessosAIAguardandoGeracaoDividaAtivaApplication _consultaProcessosAIAguardandoGeracaoDividaAtivaApp;
        private readonly IProcessoAutoInfracaoApplication _processoAutoInfracaoApp;
        private readonly IUsuarioApplication _usuarioApp;
        private readonly IProcessoAIInstanciaJulgadoraApplication _processoAIInstanciaJulgadoraApp;
        private readonly ICartorioApplication _cartorioApp;
        private readonly IConsultaInteressadoDividaAtivaAdministrativaApplication _consultaInteressadoDividaAtivaAdministrativaApp;
        private readonly IRecuperacaoCreditoApplication _recuperacaoCreditoApp;
        private readonly IDividaAtivaMemoriaCalculoApplication _memoriaCalculoApp;
        private readonly IGerarProcessoDividaAtivaTermoConfissaoApplication _gerarProcessoDividaAtivaTermoApp;
        private readonly IConsultaAnuidadeCobrancaParaEnviarParaDividaApplication consultaAnuidadeCobrancaParaEnviarParaDividaApp;

        public DividaAtivaAdministrativaController(IConsultaDividaAtivaAdministrativaApplication consultaApplication, IDividaAtivaAdmFisicaApplication dividaAtivaAdmFisicaApp,
            IPessoaApplication pessoaApplication, IIrregularidadeFiscalizadaApplication irregularidadeFiscalizadaApp, ICDASistemaLegadoApplication cdaSistemaLegadoApp,
            IBoletoApplication boletoApplication, IDividaAtivaAdmApplication dividaAtivaAdmApp, IAtualizarAndamentoDividaAtivaAdmApplication atualizarAndamentoDividaAtivaApp, IProcessoMotivoApplication processoMotivoApp,
            IGerarProcessoDividaAtivaAnuidadeApplication gerarProcessoDvAtivaAnuidadeApp, IAnuidadeCobrancaApplication anuidadeCobrancaApp, IGerarProcessoDividaAtivaAutoInfracaoApplication gerarProcessoDividaAtivaAutoInfracaoApp,
            IConsultaProcessosAIAguardandoGeracaoDividaAtivaApplication consultaProcessosAIAguardandoGeracaoDividaAtivaApp, IProcessoAutoInfracaoApplication processoAutoInfracaoApp, IUsuarioApplication usuarioApp,
            IProcessoAIInstanciaJulgadoraApplication processoAIInstanciaJulgadoraApp, ICartorioApplication cartorioApp, IConsultaInteressadoDividaAtivaAdministrativaApplication consultaInteressadoDividaAtivaAdministrativaApp,
            IRecuperacaoCreditoApplication recuperacaoCreditoApp, IGerarProcessoDividaAtivaRecuperacaoCreditoApplication gerarProcessoDividaAtivaRecuperacaoCreditoApp,
            IDividaAtivaMemoriaCalculoApplication memoriaCalculoApp, IGerarProcessoDividaAtivaTermoConfissaoApplication gerarProcessoDividaAtivaTermoApp, IConsultaAnuidadeCobrancaParaEnviarParaDividaApplication consultaAnuidadeCobrancaParaEnviarParaDividaApp)
        {
            _consultaApp = consultaApplication;
            _dividaAtivaAdmFisicaApp = dividaAtivaAdmFisicaApp;
            _pessoaApp = pessoaApplication;
            _irregularidadeFiscalizadaApp = irregularidadeFiscalizadaApp;
            _cdaSistemaLegadoApp = cdaSistemaLegadoApp;
            _boletoApp = boletoApplication;
            _dividaAtivaAdmApp = dividaAtivaAdmApp;
            _atualizarAndamentoDividaAtivaApp = atualizarAndamentoDividaAtivaApp;
            _processoMotivoApp = processoMotivoApp;
            _gerarProcessoDvAtivaAnuidadeApp = gerarProcessoDvAtivaAnuidadeApp;
            _anuidadeCobrancaApp = anuidadeCobrancaApp;
            _gerarProcessoDividaAtivaAutoInfracaoApp = gerarProcessoDividaAtivaAutoInfracaoApp;
            _consultaProcessosAIAguardandoGeracaoDividaAtivaApp = consultaProcessosAIAguardandoGeracaoDividaAtivaApp;
            _processoAutoInfracaoApp = processoAutoInfracaoApp;
            _usuarioApp = usuarioApp;
            _processoAIInstanciaJulgadoraApp = processoAIInstanciaJulgadoraApp;
            _cartorioApp = cartorioApp;
            _consultaInteressadoDividaAtivaAdministrativaApp = consultaInteressadoDividaAtivaAdministrativaApp;
            _recuperacaoCreditoApp = recuperacaoCreditoApp;
            _gerarProcessoDividaAtivaRecuperacaoCreditoApp = gerarProcessoDividaAtivaRecuperacaoCreditoApp;
            _memoriaCalculoApp = memoriaCalculoApp;
            _gerarProcessoDividaAtivaTermoApp = gerarProcessoDividaAtivaTermoApp;
            this.consultaAnuidadeCobrancaParaEnviarParaDividaApp = consultaAnuidadeCobrancaParaEnviarParaDividaApp;
        }

        [ChildActionOnly, PermissaoAcesso("Index", controller)]
        public PartialViewResult MenuAssistentePassos(int id, EPassoDividaAtiva passo)
        {
            var viewModel = _dividaAtivaAdmFisicaApp.ObterPassosParaOMenu(id);
            viewModel.Passo = passo;

            return PartialView("~/Views/DividaAtiva/Administrativa/_MenuPassos.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id, EAbaPainelVisualizacaoDividaAtiva? abaAtual = null)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = PrepararVisualizacao(id, true, abaAtual);
            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/DividaAtiva/Administrativa/Visualizar/Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("ObterValorAtualizadoCobranca", controller)]
        public ActionResult ObterValorAtualizadoCobranca(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var memoriaCalculoViewModel = _dividaAtivaAdmApp.ObterMemoriaCalculoValorAtualizadoCobranca(id, UsuarioLogado);
            if (!memoriaCalculoViewModel.EhValido) return AlertErro(memoriaCalculoViewModel.ObterMensagens());

            return PartialView("~/Views/DividaAtiva/_ModalVisualizarValorCobrancaAtualizado.cshtml", memoriaCalculoViewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("AtualizarAndamento", controller)]
        public ActionResult AtualizarAndamento(AndamentoDividaAtivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _atualizarAndamentoDividaAtivaApp.AtualizarAndamento(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.DividaAtivaID, false, EAbaPainelVisualizacaoDividaAtiva.Histórico));
        }

        [PermissaoAcesso("VisualizarInteressado", controller)]
        public ActionResult VisualizarInteressado(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = PrepararVisualizacao(id, true, EAbaPainelVisualizacaoDividaAtiva.Histórico);
            if (!viewModel.EhValido) return RedirectToAction("ConsultaInteressado");

            return View("~/Views/DividaAtiva/Administrativa/Visualizar/Interessado/Visualizar.cshtml", viewModel);
        }

        [Authorize]
        public ActionResult ImprimirMemoriaCalculo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfMemoriaCalculo", new { id })));
        }

        [Authorize]
        public ActionResult ImprimirPdfMemoriaCalculo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

           return new EmitirRelatorio(_memoriaCalculoApp.EmitirRelatorio(id));
        }


        [Authorize]
        public ActionResult ImprimirMemoriaCalculoCobranca(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfMemoriaCalculoCobranca", new { id })));
        }

        [Authorize]
        public ActionResult ImprimirPdfMemoriaCalculoCobranca(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return new EmitirRelatorio(_memoriaCalculoApp.EmitirRelatorioCobranca(id));
        }


        [Authorize]
        public ActionResult ImprimirMemoriaCalculoPagamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfMemoriaCalculoPagamento", new { id })));
        }

        [Authorize]
        public ActionResult ImprimirPdfMemoriaCalculoPagamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

           return new EmitirRelatorio(_memoriaCalculoApp.EmitirRelatorioPagamento(id));
        }

        private VisualizarDividaAtivaViewModel PrepararVisualizacao(int id, bool actionEhDaVisualizacao = false, EAbaPainelVisualizacaoDividaAtiva? abaAtivaPainelVisualizacao = null)
        {
            var viewModel = _dividaAtivaAdmApp.ObterParaVisualizarVerificandoSePodeAcessarInformacao(id, UsuarioLogado);
            if (!viewModel.EhValido && actionEhDaVisualizacao) EmiteMensagem(viewModel.ObterMensagens());

            viewModel.AbaAtivaPainelVisualizacao = abaAtivaPainelVisualizacao;
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(dividaAtivaTermoConfissaoController));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(anuidadeCobrancaController));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(processoAutoInfracaoController));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(processoAdministrativoController));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(dividaAtivaExecutivaController));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(processoAdmPostagemController));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(livroController));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProfissionalSistema"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("EmpresaSistema"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Boleto"));
            return viewModel;
        }
    }
}