namespace MVC.Controllers.Cadastro.Pessoa.Fisica.Profissional.Analista
{
    using System.Web.Mvc;
    using Application.ViewModel.Cadastro.ProfissionalSistema.AnalistaTecnico;
    using Architecture;
    public partial class AnalistaTecnicoController
    {
        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = ObterParaVisualizar(id);

            if (viewModel == null) RedirectToAction("Index");

            return View("~/Views/Cadastro/ProfissionalSistema/Analista/Visualizar.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("InserirAutorizacao", controller)]
        public ActionResult InserirAutorizacao(InserirAutorizacaoAnalistaTecnicoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = autorizacaoAnalistaTecnicoApp.InserirAutorizacao(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(),true);

            return PartialView("~/Views/Cadastro/ProfissionalSistema/Analista/_Autorizacoes.cshtml", ObterParaVisualizar(viewModel.PessoaID));
        }

        [HttpGet]
        [PermissaoAcesso("FinalizarAutorizacao", controller)]
        public ActionResult FinalizarAutorizacao(int id, int profissionalSistemaAnalistaTecnicoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var  viewModel = autorizacaoAnalistaTecnicoApp.FinalizarAutorizacao(id,profissionalSistemaAnalistaTecnicoID, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Cadastro/ProfissionalSistema/Analista/_Autorizacoes.cshtml", ObterParaVisualizar(id));
        }

        private VisualizarAutorizacaoAnalistaTecnicoViewModel ObterParaVisualizar(int id)
        {
            var viwModel = autorizacaoAnalistaTecnicoApp.ObterParaVisualizar(id);

            if (viwModel != null)
                viwModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return viwModel;
        }
    }
}