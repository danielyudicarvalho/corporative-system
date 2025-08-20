namespace MVC.Controllers.Administracao
{
    using Application.ViewModel.Administracao.Area.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class AreaController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Administracao/Area/Manutencao/Index.cshtml", new ConsultaAreaViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                MunicipiosMS = municipioApp.ObterMunicipiosUtilizadosNaArea(),
                AreasPai = areaApp.ObterAreasPaiAtivas()
            });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaAreaPaginacao(ConsultaAreaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Administracao/Area/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");


            var viewModel = areaApp.ObterParaVisualizar(id);

            if (viewModel == null) return RedirectToAction("Index");

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return View("~/Views/Administracao/Area/Visualizar/Visualizar.cshtml", viewModel);
        }


        private ConsultaAreaViewModel Consulta(ConsultaAreaViewModel viewModel)
        {
            viewModel = consultaAreaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}