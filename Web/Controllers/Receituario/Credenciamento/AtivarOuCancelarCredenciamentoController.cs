namespace MVC.Controllers.Receituario.Credenciamento
{
    using Application.ViewModel.Receituario.Credencimamento.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class ReceitaAgroCredenciamentoController
    {
        [HttpPost, PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(ConsultaReceitaAgroCredenciamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _receitaAgroCredenciamentoApp.Cancelar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            Consulta(ref viewModel);
            return PartialView("~/Views/Receituario/Credenciamento/Manutencao/_ResultadoPesquisa.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(ConsultaReceitaAgroCredenciamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _receitaAgroCredenciamentoApp.Ativar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            Consulta(ref viewModel);
            return PartialView("~/Views/Receituario/Credenciamento/Manutencao/_ResultadoPesquisa.cshtml", viewModel);
        }
    }
}