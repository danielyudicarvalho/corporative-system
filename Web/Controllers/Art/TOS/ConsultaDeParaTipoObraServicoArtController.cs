namespace MVC.Controllers.Art.TOS
{
    using Application.ViewModel.Art.TOS.DePara;
    using Architecture;
    using Domain.Logic.Entities;
    using System.Web.Mvc;

    public partial class TipoObraServicoArtController
    {
        [PermissaoAcesso("IndexDePara", controller)]
        public ActionResult IndexDePara()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaDeParaTOSViewModel
            {
                GruposVigentes = _grupoArtApp.ObterSelectListItensTodosGrupos(),
                NovosGrupos = _grupoArtApp.ObterNovoGrupoTOSDeParaSelectListItem(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };
            return View("~/Views/Art/TOS/DePara/Manutencao/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("IndexDePara", controller), HttpPost]
        public ActionResult ConsultaDeParaPaginacao(ConsultaDeParaTOSViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Art/TOS/DePara/Manutencao/_ResultadoPaginacao.cshtml", PesquisarDePara(viewModel));
        }

        [PermissaoAcesso("IndexDePara", controller)]
        public JsonResult ObterSubGrupoTOSVigenteDeParaSelect2(int grupoArtID)
        {
            return Json(_grupoArtApp.ObterSelect2SubGruposPorGrupo(grupoArtID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("IndexDePara", controller)]
        public JsonResult ObterObraServicoOuComplementoTOSVigenteDeParaSelect2(Select2Query param)
        {
            return Json(_tipoObraServicoArtApp.ObterObraServicoOuComplementoTOSVigenteDeParaSelect2(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("IndexDePara", controller)]
        public JsonResult ObterNovoSubGrupoTOSDeParaSelect2(int grupoArtID)
        {
            return Json(_grupoArtApp.ObterNovoSubGrupoTOSDeParaSelect2(grupoArtID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("IndexDePara", controller)]
        public JsonResult ObterNovaObraServicoOuComplementoTOSDeParaSelect2(Select2Query param)
        {
            return Json(_tipoObraServicoArtApp.ObterNovaObraServicoOuComplementoTOSDeParaSelect2(param), JsonRequestBehavior.AllowGet);
        }

        private ConsultaDeParaTOSViewModel PesquisarDePara(ConsultaDeParaTOSViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaDeParaTOSApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}