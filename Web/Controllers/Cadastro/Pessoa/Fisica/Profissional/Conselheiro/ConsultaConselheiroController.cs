namespace MVC.Controllers.Cadastro.Pessoa.Fisica.Profissional.Conselheiro
{
    using Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class ConselheiroController
    {
        [PermissaoAcesso("Index", _controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/ProfissionalSistema/Conselheiro/Manutencao/Index.cshtml", new ConsultaConselheiroViewModel
            {
                Areas = _consultaConselheiroApp.ObterAreasParaConsultaSelectListItem(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller)
            });
        }

        [HttpPost, PermissaoAcesso("Index", _controller)]
        public ActionResult ConsultaConselheiroPaginacao(ConsultaConselheiroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _consultaConselheiroApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Conselheiro/Manutencao/_ResultadoPesquisa.cshtml", viewModel);
        }
    }
}