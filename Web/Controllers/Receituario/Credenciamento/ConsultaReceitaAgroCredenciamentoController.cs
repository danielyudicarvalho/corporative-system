namespace MVC.Controllers.Receituario.Credenciamento
{
    using Application.ViewModel.Receituario.Credencimamento.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class ReceitaAgroCredenciamentoController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Receituario/Credenciamento/Manutencao/Index.cshtml", new ConsultaReceitaAgroCredenciamentoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaReceitaAgroCredenciamentoPaginacao(ConsultaReceitaAgroCredenciamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Receituario/Credenciamento/Manutencao/_ResultadoPesquisa.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaReceitaAgroCredenciamentoViewModel viewModel)
        {
            viewModel = _consultaReceitaAgroCredenciamentoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.UsuarioLogado = UsuarioLogado;
        }
    }
}