namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa.Manutencao;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using MVC.Controllers.Administracao;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/DividaAtiva/Administrativa/Manutencao/Index.cshtml", new ConsultaDividaAtivaAdministrativaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaDividaPaginacao(ConsultaDividaAtivaAdministrativaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/DividaAtiva/Administrativa/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }


        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterMotivosPorSituacaoProcessoAdmSelect2(ESituacaoProcessoAdministrativo situacaoProcessoAdministrativo)
        {
            return Json(_processoMotivoApp.ObteterUtilizadosPorSituacaoProcessoAdm(situacaoProcessoAdministrativo), JsonRequestBehavior.AllowGet);
        }


        private void Consulta(ref ConsultaDividaAtivaAdministrativaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}