namespace MVC.Controllers.Cadastro.Pessoa.Simplificada
{
    using Application.ViewModel.Cadastro.Pessoa.Simplificada;
    using Architecture;
    using System.Web.Mvc;

    public partial class PessoaSimplificadaController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/Pessoa/Simplificada/Manutencao/Index.cshtml", new ConsultaPessoaSimplificadaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPessoaSimplificadaPaginacao(ConsultaPessoaSimplificadaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Cadastro/Pessoa/Simplificada/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaPessoaSimplificadaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaPessoaSimplificadaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}