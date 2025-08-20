namespace MVC.Controllers.Atendimento.ConsultaPublica
{
    using Application.ViewModel.Art.TOS.DePara;
    using System.Web.Mvc;

    public partial class ConsultaPublicaController
    {
        [HttpGet]
        public ActionResult DeParaTos()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Art/Tos/DePara/ConsultaPublica/Index.cshtml", new ConsultaDeParaTOSProfissionalViewModel {UsuarioLogado = UsuarioLogado});
        }

        [HttpPost]
        public ActionResult ConsultaDeParaTos(ConsultaDeParaTOSProfissionalViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            viewModel.UsuarioLogado  =UsuarioLogado;
            _consultaDeParaTosApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            return View("~/Views/Art/Tos/DePara/ConsultaPublica/_ResultadoPaginacao.cshtml", viewModel);
        }
    }
}