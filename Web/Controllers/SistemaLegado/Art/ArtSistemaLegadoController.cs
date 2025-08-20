namespace MVC.Controllers.SistemaLegado.Art
{
    using Application.Interfaces.Modules.SistemaLegado.Art;
    using Application.Interfaces.Modules.SistemaLegado.Cadastro;
    using Application.ViewModel.Relatorios;
    using Application.ViewModel.SistemaLegado.Art.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class ArtSistemaLegadoController : BaseController
    {
        private const string controller = "ArtSistemaLegado";
        private readonly IConsultaArtSistemaLegadoApplication _consultaArtSistemaLegadoApp;
        private readonly IArtSistemaLegadoApplication _artSistemaLegadoApp;
        private readonly IArtCidadeSistemaLegadoApplication _artCidadeSistemaLegadoApp;
        private readonly IArtEntidadeSistemaLegadoApplication _artEntidadeSistemaLegadoApp;
        private readonly IProfissionalSistemaLegadoApplication _profissionalSistemaLegadoApp;
        private readonly IEmpresaSistemaLegadoApplication _empresaSistemaLegadoApp;
        private string _urlConsultaPublica => $"{WebConfig.EnderecoDaAplicacao}/ConsultaPublica/ArtSistemaLegado";

        public ArtSistemaLegadoController(IConsultaArtSistemaLegadoApplication consultaArtSistemaLegadoApp, IArtSistemaLegadoApplication artSistemaLegadoApp,
            IArtCidadeSistemaLegadoApplication artCidadeSistemaLegadoApp, IArtEntidadeSistemaLegadoApplication artEntidadeSistemaLegadoApp,
            IProfissionalSistemaLegadoApplication profissionalSistemaLegadoApp, IEmpresaSistemaLegadoApplication empresaSistemaLegadoApp)
        {
            _consultaArtSistemaLegadoApp = consultaArtSistemaLegadoApp;
            _artSistemaLegadoApp = artSistemaLegadoApp;
            _artCidadeSistemaLegadoApp = artCidadeSistemaLegadoApp;
            _artEntidadeSistemaLegadoApp = artEntidadeSistemaLegadoApp;
            _profissionalSistemaLegadoApp = profissionalSistemaLegadoApp;
            _empresaSistemaLegadoApp = empresaSistemaLegadoApp;
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(long id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _artSistemaLegadoApp.ObterPorID(id);
            if (viewModel.EhValido) return View("~/Views/SistemaLegado/Art/Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("VisualizarPorProfissional", controller)]
        public ActionResult VisualizarPorProfissional(long id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _artSistemaLegadoApp.ObterParaVisualizarPorProfissional(id, UsuarioLogado);
            if (viewModel.EhValido) return View("~/Views/SistemaLegado/Art/VisualizarPorProfissional.cshtml", ConfigurarViewModelVisualizacao(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult Imprimir(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirArt", new { id })));
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImprimirArt(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _artSistemaLegadoApp.ObterPorID(id);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return new EmitirRelatorio(_artSistemaLegadoApp.EmitirRelatorio(id, _urlConsultaPublica));
        }

        [PermissaoAcesso("ImprimirPorProfissional", controller)]
        public ActionResult ImprimirPorProfissional(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirArtPorProfissional", new { id })));
        }

        [PermissaoAcesso("ImprimirPorProfissional", controller)]
        public ActionResult ImprimirArtPorProfissional(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _artSistemaLegadoApp.ObterParaVisualizarPorProfissional(id, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return new EmitirRelatorio(_artSistemaLegadoApp.EmitirRelatorio(id, _urlConsultaPublica));
        }

        private VisualizarArtSistemaLegadoViewModel ConfigurarViewModelVisualizacao(VisualizarArtSistemaLegadoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}