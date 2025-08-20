namespace MVC.Controllers.Atendimento.ConsultaPublica
{
    using System.Web.Mvc;
    using Application.ViewModel.GestaoDocumento.ConsultaPublica;
    public partial class ConsultaPublicaController
    {
        [HttpGet]
        [AllowAnonymous]
        public ActionResult ProcedimentoManuais()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/ProcedimentoManuais/Index.cshtml", new ConsultaPublicaGeDocViewModel
            {
                Areas =  _areaApp.ObterAreasUtilizadosNoGeDocPermitidoNaConsultaPublica(),
                Servicos = _servicoApp.ObterServicosUtilizadosNoGeDocPermitidoNaConsultaPublica()
            });
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult ConsultaProcedimentoManuais(ConsultaPublicaGeDocViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            if (viewModel == null) return RedirectToAction("ReceitaAgronomica");

            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel.ValidarCaptcha(viewModel.ValorCaptcha);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            viewModel = _consultaPublicaProcedimentoOuManualApp.ConsultarPaginacao(viewModel,UsuarioLogado);

            return PartialView("~/Views/Atendimento/ConsultaPublica/ProcedimentoManuais/_ResultadoPaginacao.cshtml", viewModel);
        }
    }
}