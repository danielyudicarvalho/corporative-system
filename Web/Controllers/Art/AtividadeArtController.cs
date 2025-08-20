namespace MVC.Controllers.Art
{
    using Architecture;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Art.Atividade;
    using Application.ViewModel.Art.Atividade;

    public class AtividadeArtController : BaseController
    {
        private const string controller = "AtividadeArt";

        private readonly IConsultaAtividadeArtApplication consultaAtividadeArtApp;

        public AtividadeArtController(IConsultaAtividadeArtApplication consultaAtividadeArtApp)
        {
            this.consultaAtividadeArtApp = consultaAtividadeArtApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Art/Atividade/Index.cshtml", new PesquisaAtividadeArtViewModel());
        }

        [PermissaoAcesso("Index", controller), HttpGet]
        public ActionResult Filtrar(PesquisaAtividadeArtViewModel viewModel)
        {

            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.UsuarioLogado = UsuarioLogado;
            consultaAtividadeArtApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            return View("~/Views/Art/Atividade/_Filtrar.cshtml", viewModel);
        }
    }
}