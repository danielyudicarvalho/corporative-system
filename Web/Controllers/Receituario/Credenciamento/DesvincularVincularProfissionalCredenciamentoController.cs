namespace MVC.Controllers.Receituario.Credenciamento
{
    using Application.ViewModel.Receituario.Credencimamento;
    using Architecture;
    using System.Web.Mvc;

    public partial class ReceitaAgroCredenciamentoController
    {
        [HttpPost, PermissaoAcesso("DesvincularProfissional", controller)]
        public ActionResult DesvincularProfissional(int receitaAgroCredenciamentoID, int receitaAgroCredenciamentoProfissionalID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _receitaAgroCredenciamentoApp.DesvincularProfissional(receitaAgroCredenciamentoID, receitaAgroCredenciamentoProfissionalID, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Receituario/Credenciamento/Visualizar/_Profissionais.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("VincularProfissional", controller)]
        public ActionResult VincularProfissional(VincularProfissionalReceitaAgroCredenciamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizar = _receitaAgroCredenciamentoApp.VincularProfissional(viewModel, UsuarioLogado);
            if (!viewModelVisualizar.EhValido) return AlertErro(viewModelVisualizar.ObterMensagens());

            EmiteMensagem(viewModelVisualizar.ObterMensagens());
            viewModelVisualizar.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Receituario/Credenciamento/Visualizar/_Profissionais.cshtml", viewModelVisualizar);
        }
    }
}