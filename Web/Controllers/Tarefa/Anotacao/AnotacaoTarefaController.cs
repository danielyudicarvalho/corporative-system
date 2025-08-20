using System.Web.Mvc;
using Application.Interfaces.Modules.Administracao;
using Application.Interfaces.Modules.Administracao.Area;
using Application.Interfaces.Modules.Autenticacao;
using Application.Interfaces.Modules.Tarefa;
using Application.Interfaces.Modules.Tarefa.Manutencao;
using Application.ViewModel.Tarefa.Anotacao;
using Application.ViewModel.Tarefa.Visualizar;
using Domain.Logic.ConstantTypes.Administracao;
using MVC.Architecture;

namespace MVC.Controllers.Tarefa.Anotacao
{
    public partial class AnotacaoTarefaController : BaseController
    {
        private const string controller = "AnotacaoTarefa";
        private readonly IConsultaAnotacaoTarefaApplication _consultaApp;
        private readonly IAreaApplication _areaApp;
        private readonly IVersaoApplication _versaoApp;
        private readonly IUsuarioApplication _usuarioApp;
        private readonly ITarefaApplication _tarefaApp;

        public AnotacaoTarefaController(IConsultaAnotacaoTarefaApplication consultaApp, ITarefaApplication tarefaApp, IAreaApplication areaApp, IVersaoApplication versaoApp, IUsuarioApplication usuarioApp)
        {
            _consultaApp = consultaApp;
            _tarefaApp = tarefaApp;
            _areaApp = areaApp;
            _versaoApp = versaoApp;
            _usuarioApp = usuarioApp;
        }

        [HttpPost, PermissaoAcesso("Anotar", controller)]
        public ActionResult Anotar(TarefaAnotacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _tarefaApp.Anotar(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Tarefa/Visualizar/Controle/_VisualizarAnotacao.cshtml", ObterParaVisualizar(viewModel.AnotacaoTarefaID));
        }

        [PermissaoAcesso("Anotar", controller)]
        public JsonResult ObterUsuarios(int areaID)
        {
            return Json(_usuarioApp.ObterUsuariosLotadosNaAreaSelect2(areaID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Tarefa/Visualizar/Controle/Visualizar.cshtml", ObterParaVisualizar(id));
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterVersaoPorTipo(ETipoVersao tipo)
        {
            return Json(_versaoApp.ObterVersoesPorTipoSelect2(tipo), JsonRequestBehavior.AllowGet);
        }

        private VisualizarTarefaViewModel ObterParaVisualizar(int id)
        {
            var viewModel = _tarefaApp.ObterPorIDParaVisualizar(id);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ClassificacaoTarefa"));
            viewModel.ControllerRetorno = controller;
            return viewModel;
        }
    }
}