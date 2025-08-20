namespace MVC.Controllers.Receituario.Credenciamento
{
    using Application.ViewModel.Receituario.Credencimamento.VisualizarProfissional;
    using Architecture;
    using System.Web.Mvc;

    public partial class ReceitaAgroCredenciamentoController
    {
        [PermissaoAcesso("VisualizarProfissional", controller)]
        public ActionResult VisualizarProfissional()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!UsuarioLogado.EhProfissionalSistema) return RedirectToAction("Index", "Home");

            var viewModel = _receitaAgroCredenciamentoApp.ObterParaVisualizarProfissional(UsuarioLogado);
            
            return View("~/Views/Receituario/Credenciamento/Visualizar/Profissional/Visualizar.cshtml",viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Autorizar", controller)]
        public ActionResult Autorizar(AutorizarCredenciamentoProfissionalViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _receitaAgroCredenciamentoApp.Autorizar(viewModel, UsuarioLogado);

            if (!viewModel.EhValido)
                return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(),true);

            var listaViewModel = _receitaAgroCredenciamentoApp.ObterParaVisualizarProfissional(UsuarioLogado);

            return PartialView("~/Views/Receituario/Credenciamento/Visualizar/Profissional/_Credenciamento.cshtml", listaViewModel);
        }
    }
}