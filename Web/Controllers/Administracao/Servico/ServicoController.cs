namespace MVC.Controllers.Administracao.Servico
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Administracao.Servico;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.ViewModel.Administracao.Servico;
    using Application.Interfaces.Modules.Administracao;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Architecture;
    public partial class ServicoController : BaseController
    {
        private const string controller = "Servico";
        private readonly IServicoApplication servicoApp;
        private readonly IAreaApplication areaApp;
        private readonly ICargoApplication cargoApp;
        private readonly IUsuarioApplication usuarioApp;
        private readonly IConsultaServicoApplication consultaServicoApp;
        public ServicoController(IServicoApplication servicoApp, IAreaApplication areaApp, IUsuarioApplication usuarioApp, IConsultaServicoApplication consultaServicoApp, ICargoApplication cargoApp)
        {
            this.servicoApp = servicoApp;
            this.areaApp = areaApp;
            this.usuarioApp = usuarioApp;
            this.consultaServicoApp = consultaServicoApp;
            this.cargoApp = cargoApp;
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            return View("~/Views/Administracao/Servico/Inserir.cshtml", new ServicoViewModel { Areas = areaApp.ObterAreasAtivasSelectList() });
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(ServicoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            viewModel = servicoApp.Inserir(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
                return viewModel.EhTarefa ? RedirectToAction("Aprovador", new {id= viewModel.ServicoID}) : RedirectToAction("Index");

            viewModel.Areas = areaApp.ObterAreasAtivasSelectList();
            if (viewModel.UsuariosPermitidos != null)
                viewModel.Usuarios = usuarioApp.ObterUsuariosSelectListPorIds(viewModel.UsuariosPermitidos);

            return View("~/Views/Administracao/Servico/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            var viewModel = servicoApp.ObterPorID(id);
            viewModel.Areas = areaApp.ObterAreasAtivasSelectList();

            if (viewModel.UsuariosPermitidos != null)
                viewModel.Usuarios = usuarioApp.ObterUsuariosSelectListPorIds(viewModel.UsuariosPermitidos);

            return View("~/Views/Administracao/Servico/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(ServicoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            viewModel = servicoApp.Editar(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
                return viewModel.EhTarefa ? RedirectToAction("Aprovador", new { id = viewModel.ServicoID }) : RedirectToAction("Index");

            viewModel.Areas = areaApp.ObterAreasAtivasSelectList();
            if (viewModel.UsuariosPermitidos != null)
                viewModel.Usuarios = usuarioApp.ObterUsuariosSelectListPorIds(viewModel.UsuariosPermitidos);

            return View("~/Views/Administracao/Servico/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, PesquisaServicoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            var retorno = servicoApp.Cancelar(id, UsuarioLogado);

            EmiteMensagem(retorno.ObterMensagens(), true);

            return RedirectToAction("PesquisarServico", viewModel);
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Visualizar(int id)
        {
            var viewModel = servicoApp.ObterParVisualizar(id);

            return View("~/Views/Administracao/Servico/Visualizar.cshtml", viewModel);
        }

        [AllowAnonymous]
        public JsonResult Select2QueryServico(Select2Query param)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();
            if (!string.IsNullOrWhiteSpace(param?.q.RemoveMascara()))
            {

                param.q = param.q.RemoveMascara();
                retorno = servicoApp.ObterServicosAtivosPorDescricaoSelect2(param);
            }
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }
    }
}