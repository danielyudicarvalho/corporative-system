namespace MVC.Controllers.Reuniao.Agenda
{
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Reuniao.Agenda;
    using Application.ViewModel.Reuniao.Agenda;
    using Application.ViewModel.Reuniao.Agenda.Manutencao;
    using Architecture;
    using Domain.Logic.ConstantTypes.Administracao;
    using System.Web.Mvc;

    public partial class AgendaReuniaoController : BaseController
    {
        private const string controller = "AgendaReuniao";
        private readonly IAgendaReuniaoApplication application;
        private readonly IAreaApplication areaApp;
        private readonly IConsultaAgendaReuniaoApplication consultaApp;

        public AgendaReuniaoController(IAgendaReuniaoApplication application, IAreaApplication areaApp, IConsultaAgendaReuniaoApplication consultaApp)
        {
            this.application = application;
            this.areaApp = areaApp;
            this.consultaApp = consultaApp;
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new AgendaReuniaoViewModel
                {Areas = areaApp.ObterAreasFilhasAtivas((int) EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA)};

            return View("~/Views/Reuniao/Agenda/Inserir.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(AgendaReuniaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = application.Inserir(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            viewModel.Areas = areaApp.ObterAreasFilhasAtivas((int) EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA);

            return View("~/Views/Reuniao/Agenda/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = application.ObterParaEditar(id);

            if (viewModel.AgendaReuniaoID == 0) return RedirectToAction("Index");

            return View("~/Views/Reuniao/Agenda/Editar.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(AgendaReuniaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = application.Editar(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Reuniao/Agenda/Editar.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, ConsultaAgendaReuniaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var retornoViewModel = application.Cancelar(id, UsuarioLogado);

            EmiteMensagem(retornoViewModel.ObterMensagens(), true);

            Consulta(ref viewModel);

            return PartialView("~/Views/Reuniao/Agenda/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }
    }
}