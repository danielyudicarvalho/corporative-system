namespace MVC.Controllers.Processo.Administrativo
{
    using System.Web.Mvc;
    using Architecture;
    using Application.ViewModel.Processo.Administrativo.Documento.Assinatura.Lote;
    using Application.ViewModel.Processo.Administrativo.Documento.Assinatura;
    public partial class ProcessoAdministrativoController
    {
        [HttpGet]
        [PermissaoAcesso("SolicitarAssinatura", controller)]
        public ActionResult SolicitarAssinatura(int id, int documentoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new SolicitarAssinaturaProcessoAdmViewModel { ProcessoAdministrativoID = id, ProcessoAdmDocumentoID = documentoID };

            return PartialView("~/Views/Processo/Administrativo/Documento/_SolicitarAssinaturaModal.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("SolicitarAssinatura", controller)]
        public ActionResult SolicitarAssinatura(SolicitarAssinaturaProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdmDocumentoApp.SolicitarAssinaturaDocumento(viewModel, UsuarioLogado);
            if (!_processoAdmDocumentoApp.Entidade.EhValido)
                return AlertErro(_processoAdmDocumentoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAdmDocumentoApp.Entidade.ObterMensagens(),true);

            var visualizarViewModel = _processoAdmDocumentoApp.ObterParaVisualizar(viewModel.ProcessoAdmDocumentoID,UsuarioLogado);
            visualizarViewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaDocumento.cshtml", visualizarViewModel);
        }


        [HttpGet]
        [PermissaoAcesso("SolicitarAssinaturaEmLote", controller)]
        public ActionResult SolicitarAssinaturaEmLote(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAdmDocumentoApp.ObterParaSolicitarAssinaturaEmLote(id,UsuarioLogado);
            if(viewModel.EhValido)
                return View("~/Views/Processo/Administrativo/Documento/SolicitarAssinaturaEmLote.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new {id});
        }

        [HttpPost]
        [PermissaoAcesso("SolicitarAssinaturaEmLote", controller)]
        public ActionResult SolicitarAssinaturaEmLote(SolicitarAssinaturaEmLoteProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAdmDocumentoApp.SolicitarAssinaturaEmLote(viewModel, UsuarioLogado);


            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());


            EmiteMensagem(viewModel.ObterMensagens());

            return Json("Ok", JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("SolicitarAssinaturaEmLote", controller)]
        public PartialViewResult ObterDocumentosAtivosPorVolumeParaSolicitarAssinaturaEmLote(int id, int volumeID)
        {

            if (!UsuarioEstaLogado) return null;

            var viewModel = _processoAdmDocumentoApp.ObterDocumentosAtivosPorVolumeParaSolicitarAssinaturaEmLote(id, volumeID, UsuarioLogado);

            if (viewModel == null) return null;

            return PartialView("~/Views/Processo/Administrativo/Documento/_DocumentosAssinaturaEmLote.cshtml", viewModel);
        }

        [HttpGet]
        [PermissaoAcesso("CancelarSolicitacaoAssinatura", controller)]
        public ActionResult CancelarSolicitacaoAssinatura(CancelarSolicitacaoAssinaturaDocumentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdmDocumentoApp.CancelarSolicitacaoAssinatura(viewModel, UsuarioLogado);

            EmiteMensagem(_processoAdmDocumentoApp.Entidade.ObterMensagens(), true);

            var visualizarViewModel = _processoAdmDocumentoApp.ObterParaVisualizar(viewModel.ProcessoAdmDocumentoID,UsuarioLogado);
            visualizarViewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaDocumento.cshtml", visualizarViewModel);
        }

        [HttpPost]
        [PermissaoAcesso("InformarTextoAssinatura", controller)]
        public ActionResult InformarTextoAssinatura(InformarTextoAssinaturaDocumentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdmDocumentoApp.AtribuirInformacaoParaAssinaturaDeDocumento(viewModel, UsuarioLogado);

            if (!_processoAdmDocumentoApp.Entidade.EhValido)
                return AlertErro(_processoAdmDocumentoApp.Entidade.ObterMensagens());


            EmiteMensagem(_processoAdmDocumentoApp.Entidade.ObterMensagens(), true);

            var visualizarViewModel = _processoAdmDocumentoApp.ObterParaVisualizar(viewModel.ProcessoAdmDocumentoID, UsuarioLogado);
            visualizarViewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaDocumento.cshtml", visualizarViewModel);
        }

    }
}