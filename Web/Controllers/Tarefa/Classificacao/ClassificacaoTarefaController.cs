using System.Web.Mvc;
using Application.Interfaces.Modules.Administracao.Area;
using Application.Interfaces.Modules.Autenticacao;
using Application.Interfaces.Modules.Tarefa;
using Application.Interfaces.Modules.Tarefa.Manutencao;
using Application.ViewModel.Tarefa.Classificacao;
using Application.ViewModel.Tarefa.Visualizar;
using MVC.Architecture;

namespace MVC.Controllers.Tarefa.Classificacao
{
    [Authorize]
    public partial class ClassificacaoTarefaController : BaseController
    {
        private const string controller = "ClassificacaoTarefa";
        private readonly IConsultaClassificacaoTarefaApplication _consultaApp;
        private readonly IAreaApplication _areaApp;
        private readonly IUsuarioApplication _usuarioApp;
        private readonly ITarefaApplication _tarefaApp;

        public ClassificacaoTarefaController(IConsultaClassificacaoTarefaApplication consultaApp, IAreaApplication areaApp, IUsuarioApplication usuarioApp, ITarefaApplication tarefaApp)
        {
            _consultaApp = consultaApp;
            _areaApp = areaApp;
            _usuarioApp = usuarioApp;
            _tarefaApp = tarefaApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Tarefa/Visualizar/Controle/Visualizar.cshtml", ObterParaVisualizar(id));
        }

        [HttpPost, PermissaoAcesso("Classificar", controller)]
        public ActionResult Classificar(TarefaClassificacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _tarefaApp.Classificar(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Tarefa/Visualizar/Controle/_VisualizarClassificacao.cshtml", ObterParaVisualizar(viewModel.ClassificacaoTarefaID));
        }

        [PermissaoAcesso("Classificar", controller)]
        public JsonResult ObterUsuarios(int areaID)
        {
            return Json(_usuarioApp.ObterUsuariosLotadosNaAreaSelect2(areaID), JsonRequestBehavior.AllowGet);
        }

        private VisualizarTarefaViewModel ObterParaVisualizar(int id)
        {
            var viewModel = _tarefaApp.ObterPorIDParaVisualizar(id);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("AnotacaoTarefa"));
            viewModel.ControllerRetorno = controller;
            return viewModel;
        }
    }
}