namespace MVC.Controllers.Cadastro.Estrutura
{
    using System.Web.Mvc;
    using Application.ViewModel.Cadastro.Estrutura.Manutencao;
    using Architecture;
    public partial class EstruturaBasicaController
    {
        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = estruturaBasicaApp.ObterParaVisualizar(id);

            if (viewModel == null) return RedirectToAction("Index");

            return View("~/Views/Cadastro/Estrutura/Visualizar/Visualizar.cshtml", ConfiguaraParVisualizar(viewModel));

        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaEstruturaBasicaViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Areas = areaApp.ObterAreasQueEstaoVinculadasEstruturaBasica(),
                Cargos = cargoApp.ObterCargosAtivosVinculadosEstruturaBasica()
            };
            return View("~/Views/Cadastro/Estrutura/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPaginacao(ConsultaEstruturaBasicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Cadastro/Estrutura/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaEstruturaBasicaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

    }
}