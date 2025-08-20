namespace MVC.Controllers.Cadastro.Calendario
{
    using System.Web.Mvc;
    using Application.ViewModel.Cadastro.Calendario.Manutencao;
    using Architecture;
    public partial class CalendarioController
    {

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = calendarioApp.ObterParaVisualizar(id);

            if (viewModel == null) return RedirectToAction("Index");

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            
            return View("~/Views/Cadastro/Calendario/Visualizar/Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaCalendarioViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };
            return View("~/Views/Cadastro/Calendario/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPaginacao(ConsultaCalendarioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Cadastro/Calendario/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaCalendarioViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}