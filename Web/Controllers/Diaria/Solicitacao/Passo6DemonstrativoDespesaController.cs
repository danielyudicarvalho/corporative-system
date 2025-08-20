namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Solicitacao.Passo.DemonstrativoDespesa;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult Passo6(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _diariaSolicitacaoApp.ObterParaVisualizarDemonstrativoDespesa(id);
            if (viewModel.EhValido)
            {
                viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
                return View("~/Views/Diaria/Solicitacao/Passo/DemonstrativoDespesa/DemonstrativoDespesa.cshtml", viewModel);
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirecionarParaIndex();
        }

        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult GerarCalculoRoteiro(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _diariaSolicitacaoApp.GerarCalculoRoteiro(id, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return PartialView("~/Views/Diaria/Solicitacao/Passo/DemonstrativoDespesa/_DemonstrativoDespesa.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", Controller)]
        public ActionResult Passo6(Passo6DemonstrativoDespesaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _diariaSolicitacaoApp.InformarDemonstrativoDespesa(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirecionarParaIndex();

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return View("~/Views/Diaria/Solicitacao/Passo/DemonstrativoDespesa/DemonstrativoDespesa.cshtml", viewModel);
        }
    }
}