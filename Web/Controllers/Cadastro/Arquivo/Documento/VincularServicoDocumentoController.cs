namespace MVC.Controllers.Cadastro.Arquivo.Documento
{
    using Application.ViewModel.Cadastro.Arquivo.Documento;
    using Architecture;
    using Domain.Logic.Entities;
    using System.Web.Mvc;

    public partial class DocumentoController
    {
        [PermissaoAcesso("VincularServico", controller)]
        public ActionResult VincularServico(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _documentoApp.ObterParaVincularServicos(id);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Cadastro/Arquivo/Documento/VincularServico/VincularServico.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("VincularServico", controller)]
        public ActionResult VincularServico(DocumentoServicoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var documentoViewModel = _documentoApp.VincularServico(viewModel, UsuarioLogado);
            if (!documentoViewModel.EhValido) return AlertErro(documentoViewModel.ObterMensagens());

            EmiteMensagem(documentoViewModel.ObterMensagens());
            return PartialView("~/Views/Cadastro/Arquivo/Documento/VincularServico/_Servicos.cshtml", documentoViewModel.Servicos);
        }

        [HttpPost, PermissaoAcesso("VincularServico", controller)]
        public ActionResult DesvincularServico(DocumentoServicoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var documentoViewModel = _documentoApp.DesvincularServico(viewModel, UsuarioLogado);
            EmiteMensagem(documentoViewModel.ObterMensagens());
            return PartialView("~/Views/Cadastro/Arquivo/Documento/VincularServico/_Servicos.cshtml", documentoViewModel.Servicos);
        }

        [PermissaoAcesso("VincularServico", controller)]
        public JsonResult ObterServicosArea(int areaID)
        {
            return Json(_servicoApp.ObterServicosAtivosDeProcessoAdministrativoPorAreaSelect2(areaID, UsuarioLogado), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("VincularServico", controller)]
        public JsonResult Select2QueryArea(Select2Query param)
        {
            return Json(_areaApp.ObterAreasAtivasSelect2Query(param, UsuarioLogado?.UsuarioID ?? 0), JsonRequestBehavior.AllowGet);
        }
    }
}