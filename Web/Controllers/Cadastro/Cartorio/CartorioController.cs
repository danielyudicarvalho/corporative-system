namespace MVC.Controllers.Cadastro.Cartorio
{
    using Architecture;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Cadastro.Cartorio;
    using Application.ViewModel.Cadastro.Cartorio;
    public partial class CartorioController : BaseController
    {
        private const string controller = "Cartorio";
                                            
        private readonly IConsultaCartorioApplication consultaApp;
        private readonly ICartorioApplication cartorioApp;

        public CartorioController(IConsultaCartorioApplication consultaApp, ICartorioApplication cartorioApp)
        {
            this.consultaApp = consultaApp;
            this.cartorioApp = cartorioApp;
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/Cartorio/Inserir.cshtml",new CartorioViewModel());
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(CartorioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = cartorioApp.Inserir(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido)
                return RedirectToAction("Index");

            return View("~/Views/Cadastro/Cartorio/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(ConsultaCartorioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            cartorioApp.Cancelar(viewModel.CartorioID, UsuarioLogado);

            if (!cartorioApp.Entidade.EhValido) return AlertErro(cartorioApp.Entidade.ObterMensagens());

            EmiteMensagem(cartorioApp.Entidade.ObterMensagens());
            Consulta(ref viewModel);
            return PartialView("~/Views/Cadastro/Cartorio/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }
    }
}