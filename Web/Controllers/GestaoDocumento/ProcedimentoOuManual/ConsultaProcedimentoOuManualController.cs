namespace MVC.Controllers.GestaoDocumento.ProcedimentoOuManual
{
    using Application.ViewModel.GestaoDocumento.Manutencao;
    using Architecture;
    using System;
    using System.Web.Mvc;

    public partial class ProcedimentoOuManualController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/GestaoDocumento/ProcedimentoOuManual/Manutencao/Index.cshtml", new ConsultaGeDocViewModel
            {
                Servicos = _servicoApp.ObterServicosUtilizadosNoGeDoc(),
                Areas = _areaApp.ObterAreasUtilizadasNoGeDoc()
            });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaDocumentoPaginacao(ConsultaGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/GestaoDocumento/ProcedimentoOuManual/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult AdicionarAcessoRapido(Guid id, ConsultaGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = viewModel ?? new ConsultaGeDocViewModel();
            viewModel = _geDocApp.AdicionarAcessoRapido(id, viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/ProcedimentoOuManual/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult CancelarAcessoRapido(Guid id, ConsultaGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = viewModel ?? new ConsultaGeDocViewModel();
            viewModel = _geDocApp.CancelarAcessoRapido(id, viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/ProcedimentoOuManual/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        private ConsultaGeDocViewModel Consulta(ConsultaGeDocViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}