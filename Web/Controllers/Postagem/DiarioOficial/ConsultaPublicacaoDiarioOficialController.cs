namespace MVC.Controllers.Postagem.DiarioOficial
{

    using Architecture;
    using System.Web.Mvc;
    using Application.ViewModel;
    using Application.ViewModel.Postagem.DiarioOficial.Manutencao;

    public partial class PublicacaoDiarioOficialController
    {

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Postagem/DiarioOficial/Manutencao/Index.cshtml", new ConsultaPublicacaoDiarioOficialViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPaginacao(ConsultaPublicacaoDiarioOficialViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Postagem/DiarioOficial/Manutencao/_ResultadoConsulta.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaPublicacaoDiarioOficialViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}
