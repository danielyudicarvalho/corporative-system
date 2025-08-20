namespace MVC.Controllers.Diaria.AlcadaAprovacao
{
    using Application.Interfaces.Modules.Administracao;
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Diaria;
    using Application.Interfaces.Modules.Diaria.AlcadaAprovacao;
    using Application.ViewModel.Diaria.AlcadaAprovacao.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaAlcadaAprovacaoController : BaseController
    {
        private const string controller = "DiariaAlcadaAprovacao";
        private readonly IConsultaDiariaAlcadaAprovacaoApplication _consultaApp;
        private readonly IAreaApplication _areaApp;
        private readonly ICargoApplication _cargoApp;
        private readonly IDiariaAlcadaAprovacaoApplication _alcadaAprovacaoApp;
        private readonly IDiariaAutorizadorApplication _diariaAutorizadorApp;

        public DiariaAlcadaAprovacaoController(IConsultaDiariaAlcadaAprovacaoApplication consultaApp, IAreaApplication areaApp, ICargoApplication cargoApp,
            IDiariaAlcadaAprovacaoApplication alcadaAprovacaoApp, IDiariaAutorizadorApplication diariaAutorizadorApp)
        {
            _consultaApp = consultaApp;
            _areaApp = areaApp;
            _cargoApp = cargoApp;
            _alcadaAprovacaoApp = alcadaAprovacaoApp;
            _diariaAutorizadorApp = diariaAutorizadorApp;
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _alcadaAprovacaoApp.ObterParaVisualizar(id);
            if (viewModel.EhValido) return View("~/Views/Diaria/AlcadaAprovacao/Visualizar/Visualizar.cshtml", ConfigurarParaVisualizar(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _alcadaAprovacaoApp.Ativar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/AlcadaAprovacao/Visualizar/_Visualizar.cshtml", ConfigurarParaVisualizar(viewModel));
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _alcadaAprovacaoApp.Cancelar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/AlcadaAprovacao/Visualizar/_Visualizar.cshtml", ConfigurarParaVisualizar(viewModel));
        }

        private VisualizarDiariaAlcadaAprovacaoViewModel ConfigurarParaVisualizar(VisualizarDiariaAlcadaAprovacaoViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}