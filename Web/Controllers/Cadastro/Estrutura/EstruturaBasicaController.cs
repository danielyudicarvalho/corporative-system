namespace MVC.Controllers.Cadastro.Estrutura
{
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Administracao;
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Cadastro.Calendario;
    using Application.Interfaces.Modules.Cadastro.Estrutura;
    using Application.ViewModel.Cadastro.Estrutura;
    using Application.ViewModel.Cadastro.Estrutura.Visualizar;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities;
    using Architecture;
    public partial class EstruturaBasicaController : BaseController
    {
        private const string controller = "EstruturaBasica";

        private readonly IConsultaEstruturaBasicaApplication consultaApp;
        private readonly IEstruturaBasicaApplication estruturaBasicaApp;
        private readonly IAreaApplication areaApp;
        private readonly ICalendarioApplication calendarioApp;
        private readonly ICargoApplication cargoApp;
        private readonly IPessoaFisicaApplication pessoaFisicaApp;

        public EstruturaBasicaController(IConsultaEstruturaBasicaApplication consultaApp, IAreaApplication areaApp, ICalendarioApplication calendarioApp, IEstruturaBasicaApplication estruturaBasicaApp, ICargoApplication cargoApp, IPessoaFisicaApplication pessoaFisicaApp)
        {
            this.consultaApp = consultaApp;
            this.areaApp = areaApp;
            this.calendarioApp = calendarioApp;
            this.estruturaBasicaApp = estruturaBasicaApp;
            this.cargoApp = cargoApp;
            this.pessoaFisicaApp = pessoaFisicaApp;
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new EstruturaBasicaViewModel
            {
                Areas = areaApp.ObterAtivasQuePossuamCargosDaEstruturaBasica(),
                Calendarios = calendarioApp.ObterValidoPorTipos(new []{ETipoCalendario.Permanente,ETipoCalendario.Provisório})
            };
            return View("~/Views/Cadastro/Estrutura/Inserir.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(EstruturaBasicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = estruturaBasicaApp.Inserir(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new{id = viewModel.EstruturaBasicaID});

            viewModel.Areas = areaApp.ObterAtivasQuePossuamCargosDaEstruturaBasica();
            viewModel.Calendarios = calendarioApp.ObterValidoPorTipos(new[] {ETipoCalendario.Permanente, ETipoCalendario.Provisório});
        
            return View("~/Views/Cadastro/Estrutura/Inserir.cshtml", viewModel);
        }


        [HttpPost]
        [PermissaoAcesso("InserirIntegrante", controller)]
        public ActionResult InserirIntegrante(IntegranteEstruturaBasicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = estruturaBasicaApp.InserirIntegrante(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(),true);

            return PartialView("~/Views/Cadastro/Estrutura/Visualizar/_IntegrantesAtivos.cshtml",ConfiguaraParVisualizar(estruturaBasicaApp.ObterParaVisualizar(viewModel.EstruturaBasicaID)));
        }

        [HttpPost]
        [PermissaoAcesso("InserirIntegrante", controller)]
        public ActionResult InserirIntegranteSuplente(IntegranteEstruturaBasicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = estruturaBasicaApp.InserirIntegranteSuplente(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Cadastro/Estrutura/Visualizar/_IntegrantesAtivos.cshtml", ConfiguaraParVisualizar(estruturaBasicaApp.ObterParaVisualizar(viewModel.EstruturaBasicaID)));
        }


        [HttpPost]
        [PermissaoAcesso("FinalizarIntegrante", controller)]
        public ActionResult FinalizarIntegrante(int id, int pessoaAreaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = estruturaBasicaApp.FinalizarIntegrante(id,pessoaAreaID, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Cadastro/Estrutura/Visualizar/_Integrantes.cshtml", ConfiguaraParVisualizar(viewModel));
        }

        [HttpPost]
        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = estruturaBasicaApp.Cancelar(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Cadastro/Estrutura/Visualizar/_Visualizar.cshtml", ConfiguaraParVisualizar(viewModel));
        }

        [PermissaoAcesso("InserirIntegrante", controller)]
        public JsonResult ObterCargosPorAreaSelect2(int areaID)
        {
            return Json(cargoApp.ObterCargosAtivosVinculadosEstruturaBasicaPorAreaSelect2(areaID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("InserirIntegrante", controller)]
        public JsonResult ObterPessoaPorCpfOuNomeSelect2(Select2Query param)
        {
            return Json(pessoaFisicaApp.ObterPorCpfOuNomeSelect2(param, UsuarioLogado.UsuarioID),JsonRequestBehavior.AllowGet);
        }

        private VisualizarEstruturaBasicaViewModel ConfiguaraParVisualizar(VisualizarEstruturaBasicaViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}