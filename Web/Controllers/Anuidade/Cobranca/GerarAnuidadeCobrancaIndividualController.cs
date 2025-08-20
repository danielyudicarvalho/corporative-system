namespace MVC.Controllers.Anuidade.Cobranca
{
    using Application.ViewModel.Anuidade.Cobranca.Gerar.Individual;
    using Architecture;
    using System.Web.Mvc;

    public partial class AnuidadeCobrancaController
    {
        [PermissaoAcesso("GerarIndividual", controller)]
        public ActionResult GerarIndividual()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Anuidade/Cobranca/GerarIndividual/Gerar.cshtml", new GerarCobrancaIndividualAnuidadeViewModel());
        }

        [HttpPost, PermissaoAcesso("GerarIndividual", controller)]
        public ActionResult GerarIndividual(GerarCobrancaIndividualAnuidadeViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _anuidadeCobrancaApp.GerarCobrancaIndividual(viewModel, UsuarioLogado);
            if (!viewModel.EhValido)
                return PartialView("~/Views/Anuidade/Cobranca/GerarIndividual/_ResultadoConsulta.cshtml", PesquisaEmpresaProfissionalGerarIndividual(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            viewModel.EmpresaSistema = null;
            viewModel.ProfissionalSistema = null;
            return PartialView("~/Views/Anuidade/Cobranca/GerarIndividual/_ResultadoConsulta.cshtml", viewModel);
        }

        [PermissaoAcesso("GerarIndividual", controller)]
        public ActionResult PesquisaEmpresaProfissionalIndividual(GerarCobrancaIndividualAnuidadeViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Anuidade/Cobranca/GerarIndividual/_ResultadoConsulta.cshtml", PesquisaEmpresaProfissionalGerarIndividual(viewModel));
        }

        private GerarCobrancaIndividualAnuidadeViewModel PesquisaEmpresaProfissionalGerarIndividual(GerarCobrancaIndividualAnuidadeViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _pesquisaEmpresaProfissionalApp.ConsultarIndividual(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            if (!viewModel.EhValido) EmiteMensagem(viewModel.ObterMensagens(), true);

            return viewModel;
        }
    }
}