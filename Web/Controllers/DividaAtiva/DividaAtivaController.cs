namespace MVC.Controllers.DividaAtiva
{
    using System.Web.Mvc;
    using Application.Interfaces.Modules.DividaAtiva.Interessado;
    using Application.Interfaces.Modules.Cadastro;
    using Domain.Logic.Entities;
    using Application.ViewModel.DividaAtiva.Visualizar.Interessado;
    using Architecture;
    public class DividaAtivaController : BaseController
    {

        private const string controller = "DividaAtiva";
        private readonly IConsultaDividaAtivaInsteressadoApplication consultaDividaAtivaInsteressadoApp;
        private readonly IPessoaApplication pessoaApp;

        public DividaAtivaController(IConsultaDividaAtivaInsteressadoApplication consultaDividaAtivaInsteressadoApp, IPessoaApplication pessoaApp)
        {
            this.consultaDividaAtivaInsteressadoApp = consultaDividaAtivaInsteressadoApp;
            this.pessoaApp = pessoaApp;
        }


        [PermissaoAcesso("PesquisarInteressado", controller)]
        public ActionResult PesquisarInteressado()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!UsuarioLogado.EhFuncionarioDoCrea) return RedirectToAction("VisualizarInteressado");

            return View("~/Views/DividaAtiva/Interessado/Visualizar/PessoaInteressadaVisualizar.cshtml", new VisualizarDividaAtivaInteressadoViewModel{UsuarioLogado = UsuarioLogado});
        }

        [PermissaoAcesso("PesquisarInteressado", controller)]
        public ActionResult VisualizarInteressado(int? pessoaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (UsuarioLogado.EhFuncionarioDoCrea && (pessoaID == null || pessoaID == 0)) return RedirectToAction("PesquisarInteressado");

            if (!UsuarioLogado.EhFuncionarioDoCrea)
                pessoaID = null;

            var viewModel = consultaDividaAtivaInsteressadoApp.ObterDividasEmAbertoPorPessoaID(pessoaID ?? UsuarioLogado.PessoaJuridicaID ?? UsuarioLogado.PessoaID, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("DividaAtivaTermoConfissao"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("DividaAtivaExecutiva"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("DividaAtivaAdministrativa"));

            return View("~/Views/DividaAtiva/Interessado/Visualizar/Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("PesquisarInteressado", controller)]
        public JsonResult ObterPessoasSelect2Query(Select2Query param)
        {
            return Json(pessoaApp.ObterPessoasPorNomeCpfCnpjSelect2(param), JsonRequestBehavior.AllowGet);
        }
    }
}