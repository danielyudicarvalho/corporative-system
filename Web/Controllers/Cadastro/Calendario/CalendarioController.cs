namespace MVC.Controllers.Cadastro.Calendario
{
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Autenticacao;
    using System.Collections.Generic;
    using Application.ViewModel.Cadastro.Calendario;
    using Application.Interfaces.Modules.Cadastro.Calendario;
    using Architecture;
    using Application.Interfaces.Modules.Autenticacao.Perfil;

    public partial class CalendarioController : BaseController
    {
        private const string controller = "Calendario";
        private readonly IConsultaCalendarioApplication consultaApp;
        private readonly ICalendarioApplication calendarioApp;
        private readonly IMetodoApplication metodoApp;
        private readonly IPerfilApplication perfilApp;
        public CalendarioController(IConsultaCalendarioApplication consultaApp, ICalendarioApplication calendarioApp, IPerfilApplication perfilApp, IMetodoApplication metodoApp)
        {
            this.consultaApp = consultaApp;
            this.calendarioApp = calendarioApp;
            this.perfilApp = perfilApp;
            this.metodoApp = metodoApp;
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            LimparSessaoCalendarioPerfis();

            return View("~/Views/Cadastro/Calendario/Inserir.cshtml", new CalendarioViewModel());
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(CalendarioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.PerfisAtivos = CalendarioPerfis;
            viewModel = calendarioApp.Inserir(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Cadastro/Calendario/Inserir.cshtml", viewModel);

            LimparSessaoCalendarioPerfis();

            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            LimparSessaoCalendarioPerfis();

            var viewModel = calendarioApp.ObterParaEditar(id);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }

            CalendarioPerfis = viewModel.PerfisAtivos;

            return View("~/Views/Cadastro/Calendario/Editar.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(CalendarioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.PerfisAtivos = CalendarioPerfis;
            viewModel = calendarioApp.Editar(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Cadastro/Calendario/Editar.cshtml", viewModel);

            LimparSessaoCalendarioPerfis();

            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = calendarioApp.Cancelar(id,UsuarioLogado);

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            EmiteMensagem(viewModel.ObterMensagens());

            return View("~/Views/Cadastro/Calendario/Visualizar/_Visualizar.cshtml", viewModel);
        }


        [PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarPerfil(CalendarioPerfilViewModel perfilViewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new CalendarioViewModel(CalendarioPerfis);

            viewModel.AdicionarPerfil(perfilViewModel);
            EmiteMensagem(viewModel.ObterMensagens(), true);
            CalendarioPerfis = viewModel.PerfisAtivos;

            return PartialView("~/Views/Cadastro/Calendario/Perfil/_Perfis.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult RemoverPerfil(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new CalendarioViewModel(CalendarioPerfis);

            viewModel.RemoverPerfil(id);
            EmiteMensagem(viewModel.ObterMensagens(), true);
            CalendarioPerfis = viewModel.PerfisAtivos;

            return PartialView("~/Views/Cadastro/Calendario/Perfil/_Perfis.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult RemoverTodosPerfis()
        {
            LimparSessaoCalendarioPerfis();
            return Json("Ok", JsonRequestBehavior.AllowGet);
        }


        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterMetodosSelec2(int perfilID)
        {
            return Json(metodoApp.ObterPorPerfilID(perfilID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterPerfisSelect2()
        {
            return Json(perfilApp.ObterAtivos(), JsonRequestBehavior.AllowGet);
        }

        private void LimparSessaoCalendarioPerfis()
        {
            CalendarioPerfis = null;
        }

        private IList<CalendarioPerfilViewModel> CalendarioPerfis
        {
            get
            {
                var lista = Session["CalendarioPerfis"] as List<CalendarioPerfilViewModel>;
                if (lista == null)
                {
                    lista = new List<CalendarioPerfilViewModel>();
                    Session["CalendarioPerfis"] = lista;
                }

                return lista;
            }
            set { Session["CalendarioPerfis"] = value; }
        }
    }
}