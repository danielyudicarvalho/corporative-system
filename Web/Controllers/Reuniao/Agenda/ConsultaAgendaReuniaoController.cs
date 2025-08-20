namespace MVC.Controllers.Reuniao.Agenda
{
    using System.Web.Mvc;
    using Application.ViewModel.Reuniao.Agenda.Manutencao;
    using Architecture;
    public partial class AgendaReuniaoController
    {
        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = application.ObterParaVisualizar(id);

            if (viewModel?.AgendaReuniaoID == 0) return RedirectToAction("Index");
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ReuniaoPauta"));

            return View("~/Views/Reuniao/Agenda/Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaAgendaReuniaoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };
            return View("~/Views/Reuniao/Agenda/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPaginacao(ConsultaAgendaReuniaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Reuniao/Agenda/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaAgendaReuniaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}