namespace MVC.Controllers.Cadastro.Avaliacao
{
    using Application.ViewModel.Cadastro.Avaliacao;
    using Architecture;
    using System.Web.Mvc;
    public partial class AvaliacaoController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaAvaliacaoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Avaliadores = pessoaFisicaApp.ObterAvaliadoresSelectList(),
                Avaliados = pessoaFisicaApp.ObterAvaliadosSelectList()
            };

            return View("~/Views/Cadastro/Avaliacao/Consulta/Index.cshtml", viewModel);
        }
        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Filtrar(ConsultaAvaliacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Pesquisar(ref viewModel);

            return PartialView("~/Views/Cadastro/Avaliacao/Consulta/_Filtrar.cshtml", viewModel);
        }
        [PermissaoAcesso("Index", controller)]
        private void Pesquisar(ref ConsultaAvaliacaoViewModel viewModel)
        {
            viewModel = consultaAvaliacaoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(ConsultaAvaliacaoViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Cancelar(id);
            EmiteMensagem(business.ObterMensagens(), true);
            Pesquisar(ref viewModel);
            return PartialView("~/Views/Cadastro/Avaliacao/Consulta/_Filtrar.cshtml", viewModel);
        }
        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(ConsultaAvaliacaoViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Ativar(id);
            EmiteMensagem(business.ObterMensagens(), true);
            Pesquisar(ref viewModel);
            return PartialView("~/Views/Cadastro/Avaliacao/Consulta/_Filtrar.cshtml", viewModel);
        }

    }
}