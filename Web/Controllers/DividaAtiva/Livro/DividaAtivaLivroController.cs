namespace MVC.Controllers.DividaAtiva.Livro
{
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.DividaAtiva.Livro;
    using Application.ViewModel.DividaAtiva.Livro;
    public partial class DividaAtivaLivroController : BaseController
    {

        private const string controller = "DividaAtivaLivro";
        private readonly IDividaAtivaLivroApplication app;
        private readonly IConsultaDividaAtivaLivroApplication consultaApp;

        public DividaAtivaLivroController(IDividaAtivaLivroApplication app, IConsultaDividaAtivaLivroApplication consultaApp)
        {
            this.app = app;
            this.consultaApp = consultaApp;
        }

        [HttpGet]
        [PermissaoAcesso("Novo", controller)]
        public ActionResult Novo()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");


            return View("~/Views/DividaAtiva/Livro/Novo.cshtml");
        }


        [HttpPost, PermissaoAcesso("Novo", controller)]
        public ActionResult Novo(NovoLivroDividaAtivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = app.Novo(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
                return RedirectToAction("Index");

            return View("~/Views/DividaAtiva/Livro/Novo.cshtml",viewModel);
        }

        [HttpGet]
        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");


            return View("~/Views/DividaAtiva/Livro/Visualizar/Visualizar.cshtml", ObterParaVisualizar(id));
        }


        [HttpGet]
        [PermissaoAcesso("Finalizar", controller)]
        public ActionResult Finalizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = app.Finalizar(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/DividaAtiva/Livro/Visualizar/_Visualizar.cshtml", ObterParaVisualizar(id));
        }

        private VisualizarDividaAtivaLivroViewModel ObterParaVisualizar(int id)
        {
            var viewModel = app.ObterParaVisualizar(id);

            if (viewModel == null) return null;

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("DividaAtivaAdministrativa"));

            return viewModel;
        }
    }
}