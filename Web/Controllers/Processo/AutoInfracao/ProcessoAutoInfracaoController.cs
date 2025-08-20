namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.Arquivo;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Application.Interfaces.Modules.Fiscalizacao.AutoInfracao;
    using Application.Interfaces.Modules.Fiscalizacao.Cadastro;
    using Application.Interfaces.Modules.Fiscalizacao.DefesaRecurso;
    using Application.Interfaces.Modules.Fiscalizacao.Ficha;
    using Application.Interfaces.Modules.Processo;
    using Application.Interfaces.Modules.Processo.Administrativo.Manutencao;
    using Application.Interfaces.Modules.Processo.AutoInfracao;
    using Application.Interfaces.Modules.Processo.AutoInfracao.Manutencao;
    using Application.Interfaces.Modules.SistemaLegado.Art;
    using Application.ViewModel.Processo.AutoInfracao;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController : BaseController
    {
        private const string _controller = "ProcessoAutoInfracao";
        private readonly IProcessoAutoInfracaoApplication _processoAutoInfracaoApp;
        private readonly IConsultaProcessoAdmApplication _consultaProcessoAdmApp;
        private readonly IPessoaFisicaApplication _pessoaFisicaApp;
        private readonly IIrregularidadeFiscalizadaApplication _irregularidadeFiscalizadaApp;
        private readonly IMunicipioApplication _municipioApp;
        private readonly IConsultaProcessoAutoInfracaoApplication _consultaProcessoAIApp;
        private readonly IProfissionalSistemaApplication _profissionalSistemaApp;
        private readonly IProcessoAIInstanciaJulgadoraApplication _processoAIInstanciaJulgadoraApp;
        private readonly IProcessoMotivoApplication _processoMotivoApp;
        private readonly IArtApplication _artApp;
        private readonly IArtSistemaLegadoApplication _artSistemaLegadoApp;
        private readonly IAutoInfracaoApplication _autoInfracaoApplication;
        private readonly IDefesaRecursoApplication _defesaRecursoApp;
        private readonly IFichaVisitaApplication _fichaVisitaApp;
        private readonly IUsuarioApplication _usuarioApp;
        private readonly IConsultaProcessoAIEmpresaProfissionalApplication _consultaProcessoAIEmpresaProfissionalApp;
        private readonly IBoletoApplication _boletoApp;
        private readonly IConsultaProcessoAutoInfracaoJulgadoApplication _consultaProcessoAIJulgadoApp;
        private readonly IAnexoApplication _anexoApp;

        public ProcessoAutoInfracaoController(IProfissionalSistemaApplication profissionalSistemaApp, IProcessoAIInstanciaJulgadoraApplication processoAIInstanciaJulgadoraApp,
            IProcessoAutoInfracaoApplication processoAutoInfracaoApp, IConsultaProcessoAdmApplication consultaProcessoAdmApp,
            IIrregularidadeFiscalizadaApplication irregularidadeFiscalizadaApp, IMunicipioApplication municipioApp, IConsultaProcessoAutoInfracaoApplication consultaProcessoAIApp,
            IProcessoMotivoApplication processoMotivoApp, IArtApplication artApp, IArtSistemaLegadoApplication artSistemaLegadoApp,
            IAutoInfracaoApplication autoInfracaoApplication, IDefesaRecursoApplication defesaRecursoApp, IFichaVisitaApplication fichaVisitaApp, IUsuarioApplication usuarioApp,
            IConsultaProcessoAIEmpresaProfissionalApplication consultaProcessoAIEmpresaProfissionalApp, IBoletoApplication boletoApp,
            IConsultaProcessoAutoInfracaoJulgadoApplication consultaProcessoAIJulgadoApp, IPessoaFisicaApplication pessoaFisicaApp, IAnexoApplication anexoApp)
        {
            _processoAutoInfracaoApp = processoAutoInfracaoApp;
            _consultaProcessoAdmApp = consultaProcessoAdmApp;
            _irregularidadeFiscalizadaApp = irregularidadeFiscalizadaApp;
            _municipioApp = municipioApp;
            _consultaProcessoAIApp = consultaProcessoAIApp;
            _profissionalSistemaApp = profissionalSistemaApp;
            _processoAIInstanciaJulgadoraApp = processoAIInstanciaJulgadoraApp;
            _processoMotivoApp = processoMotivoApp;
            _artApp = artApp;
            _artSistemaLegadoApp = artSistemaLegadoApp;
            _autoInfracaoApplication = autoInfracaoApplication;
            _defesaRecursoApp = defesaRecursoApp;
            _fichaVisitaApp = fichaVisitaApp;
            _usuarioApp = usuarioApp;
            _consultaProcessoAIEmpresaProfissionalApp = consultaProcessoAIEmpresaProfissionalApp;
            _boletoApp = boletoApp;
            _consultaProcessoAIJulgadoApp = consultaProcessoAIJulgadoApp;
            _pessoaFisicaApp = pessoaFisicaApp;
            _anexoApp = anexoApp;
        }

        [PermissaoAcesso("Visualizar", _controller)]
        public ActionResult Visualizar(int id, EAbaVisualizarProcessoAutoInfracao? abaAtiva)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.ObterParaVisualizar(id);
            if (viewModel.EhValido) return View("~/Views/Processo/AutoInfracao/Visualizar/Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModel, abaAtiva ?? EAbaVisualizarProcessoAutoInfracao.Histórico));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");

        }

        [PermissaoAcesso("GerarTituloFinanceiro", _controller)]
        public ActionResult GerarTituloFinanceiro(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.GerarTituloFinanceiro(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [PermissaoAcesso("GerarTituloFinanceiro", _controller)]
        public ActionResult GerarSegundaViaBoleto(Gerar2ViaBoletoProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAutoInfracaoApp.GerarSegundaViaBoleto(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());

            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(_processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID), EAbaVisualizarProcessoAutoInfracao.Pagamento));
        }

        [PermissaoAcesso("BloquearDesbloquearCertidao", _controller)]
        public ActionResult BloquearDesbloquearCertidao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.BloquearDesbloquearCertidao(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }


        [PermissaoAcesso("Interromper", _controller)]
        public ActionResult Interromper(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.Interromper(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(),true);

            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModel, EAbaVisualizarProcessoAutoInfracao.Histórico));
        }

        [PermissaoAcesso("RemoverImpedimento", _controller)]
        public ActionResult RemoverImpedimento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.RemoverImpedimento(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModel, EAbaVisualizarProcessoAutoInfracao.Histórico));
        }


        [PermissaoAcesso("ImprimirBoletoPorParcela", _controller)]
        public ActionResult ImprimirBoletoPorParcela(int tituloID, int numeroParcela)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return RedirectToAction("ImprimirBoletoPorParcelaBloqueandoSegundaViaManutencao", "Boleto", new { tituloID, numeroParcela });
        }

        private VisualizarProcessoAutoInfracaoViewModel ConfigurarViewModelVisualizacao(VisualizarProcessoAutoInfracaoViewModel viewModel, EAbaVisualizarProcessoAutoInfracao abaAtiva)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.AbaAtual = abaAtiva;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdmPostagem"));
            return viewModel;
        }
    }
}