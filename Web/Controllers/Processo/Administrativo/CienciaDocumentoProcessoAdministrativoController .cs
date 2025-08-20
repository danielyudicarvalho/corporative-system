namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Processo.Administrativo.Documento.Ciencia;
    using Application.ViewModel.Processo.Administrativo.Manutencao.Documento;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcessoAdministrativoController
    {
        [PermissaoAcesso("SolicitarCiencia", controller)]
        public ActionResult SolicitarCiencia(int id, int processoAdmDocumentoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new SolicitarCienciaDocumentoProcessoAdmViewModel
            {
                ProcessoAdministrativoID = id,
                ProcessoAdmDocumentoID = processoAdmDocumentoID,
                UsuarioLogado = UsuarioLogado
            };
            viewModel.ConfigurarViewModel(_cienciaDocumentoProcessoAdministrativoApp, _areaApp, _usuarioApp, _processoAdministrativoApp);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Visualizar", new { id });

            return View("~/Views/Processo/Administrativo/Documento/SolicitarCiencia.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("SolicitarCiencia", controller)]
        public ActionResult SolicitarCiencia(SolicitarCienciaDocumentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _cienciaDocumentoProcessoAdministrativoApp.SolicitarCiencia(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens(), true);

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAdministrativoID });

            return RedirectToAction("SolicitarCiencia", new { id = viewModel.ProcessoAdministrativoID, processoAdmDocumentoID = viewModel.ProcessoAdmDocumentoID });
        }

        [PermissaoAcesso("DarCiencia", controller)]
        public ActionResult DarCiencia()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new CienciaDocumentoProcessoAdmViewModel { Ciencias = _consultaProcessoAdmDocumentoCienciaApp.ObterDocumentosPendentesDeVisto(UsuarioLogado) };
            return View("~/Views/Processo/Administrativo/Documento/Ciencia/DarCiencia.cshtml", ConsultaDocumentoCienciaRealizada(viewModel));
        }

        [HttpPost, PermissaoAcesso("DarCiencia", controller)]
        public ActionResult DarCiencia(CienciaDocumentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.EstadoValido();
            if (viewModel.EhValido) viewModel = _cienciaDocumentoProcessoAdministrativoApp.DarCiencia(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
            viewModel.Ciencias = _consultaProcessoAdmDocumentoCienciaApp.ObterDocumentosPendentesDeVisto(UsuarioLogado);
            return View("~/Views/Processo/Administrativo/Documento/Ciencia/DarCiencia.cshtml", ConsultaDocumentoCienciaRealizada(viewModel));
        }

        [HttpPost, PermissaoAcesso("DarCiencia", controller)]
        public ActionResult ConsultaDocumentoCienciaRealizadaPaginacao(CienciaDocumentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/Administrativo/Documento/Ciencia/_CienciaJaRealizada.cshtml", ConsultaDocumentoCienciaRealizada(viewModel));
        }

        [HttpPost, PermissaoAcesso("ExcluirCiencia", controller)]
        public ActionResult ExcluirCiencia(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _cienciaDocumentoProcessoAdministrativoApp.ExcluirCiencia(id, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            viewModel.ProcessoAdmDocumento.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.ProcessoAdmDocumento.UsuarioLogado = UsuarioLogado;
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/Administrativo/Visualizar/Documento/_Ciencias.cshtml", viewModel.ProcessoAdmDocumento);
        }

        private CienciaDocumentoProcessoAdmViewModel ConsultaDocumentoCienciaRealizada(CienciaDocumentoProcessoAdmViewModel viewModel)
        {
            viewModel.ConsultaCienciaJaRealizada = viewModel.ConsultaCienciaJaRealizada ?? new ConsultaDocumentoCienciaViewModel();
            viewModel.ConsultaCienciaJaRealizada.PaginaAtual = viewModel.PaginaAtual;
            viewModel.ConsultaCienciaJaRealizada = _consultaProcessoAdmDocumentoCienciaApp.ConsultaDocumentoCienciaRealizadaPaginacao(viewModel.ConsultaCienciaJaRealizada, UsuarioLogado);
            viewModel.QtdItens = viewModel.ConsultaCienciaJaRealizada.QtdItens;
            viewModel.QtdPaginas = viewModel.ConsultaCienciaJaRealizada.QtdPaginas;
            viewModel.InicioPesquisa = viewModel.ConsultaCienciaJaRealizada.InicioPesquisa;
            viewModel.PaginaAtual = viewModel.ConsultaCienciaJaRealizada.PaginaAtual;
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}