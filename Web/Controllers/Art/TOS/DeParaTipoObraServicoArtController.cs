namespace MVC.Controllers.Art.TOS
{
    using Application.ViewModel.Art.TOS;
    using Application.ViewModel.Art.TOS.DePara;
    using Architecture;
    using System.Web.Mvc;

    public partial class TipoObraServicoArtController
    {
        [PermissaoAcesso("DePara", controller)]
        public ActionResult DePara()
        {
            return View("~/Views/Art/TOS/DePara/DePara.cshtml", new DeParaTipoObraServicoViewModelcs(_grupoArtApp.ObterTodosGruposQueNaoPossuamCodigoDoConfea()));
        }
        [PermissaoAcesso("DePara", controller)]
        public PartialViewResult ObterObraServicoSemDePara(int grupoID, bool utilizadoEmART)
        {
            return PartialView("~/Views/Art/TOS/DePara/_DePara.cshtml", new DeParaTipoObraServicoViewModelcs(_tipoObraServicoArtApp.ObterTodosTiposObraServicoPorGrupoQueAindaNaoPossuamDePara(grupoID,utilizadoEmART), _grupoArtApp.ObterTodosGruposComCogidoDoConfea()));
        }
        [PermissaoAcesso("DePara", controller)]
        public JsonResult ObterTodosTiposObraServicoPorGrupoComCogidoDoConfea(int grupoArtID)
        {
            var retorno = _tipoObraServicoArtApp.ObterTodosTiposObraServicoPorGrupoComCogidoDoConfeaSelect2(grupoArtID);
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }
        [PermissaoAcesso("DePara", controller)]
        public JsonResult InformarDePara(int tipoObraServicoID, int novoTipoObraServicoID)
        {
            _deParaTipoObraServicoArtApp.Informar(tipoObraServicoID,novoTipoObraServicoID,UsuarioLogado);
            return Json(new{status = _deParaTipoObraServicoArtApp.Entidade.EhValido, mensagem = _deParaTipoObraServicoArtApp.Entidade.ObterMensagensPorExtenso()}, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("DePara", controller)]
        public JsonResult CancelarDeParaJson(int tipoObraServicoID)
        {
            _deParaTipoObraServicoArtApp.CancelarDePara(tipoObraServicoID,UsuarioLogado);
            return Json(new { status = _deParaTipoObraServicoArtApp.Entidade.EhValido, mensagem = _deParaTipoObraServicoArtApp.Entidade.ObterMensagensPorExtenso() }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("CancelarDePara", controller)]
        public ActionResult CancelarDePara(int id, ConsultaDeParaTOSViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _deParaTipoObraServicoArtApp.CancelarDePara(id, UsuarioLogado);
            EmiteMensagem(_deParaTipoObraServicoArtApp.Entidade.ObterMensagens());
            return PartialView("~/Views/Art/TOS/DePara/Manutencao/_ResultadoPaginacao.cshtml", PesquisarDePara(viewModel));
        }
    }
}