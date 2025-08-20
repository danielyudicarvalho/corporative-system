namespace MVC.Controllers.RecuperacaoCredito
{
    using Application.ViewModel.RecuperacaoCredito.Passo5;
    using Architecture;
    using System.Web.Mvc;

    public partial class RecuperacaoCreditoController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo5(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _recuperacaoCreditoApp.ObterParaFinalizar(id);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            AdicionarRelatorioNaSessao(_recuperacaoCreditoApp.EmitirRelatorioTermoConfissao(viewModel));
            return View("~/Views/RecuperacaoCredito/Passo5/Passo5.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo5(RecuperacaoCreditoPasso5ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.AdicionarRelatorio(new EmitirRelatorio(_recuperacaoCreditoApp.EmitirRelatorioTermoConfissao(viewModel)).ObtemRelatorioBinario());
            viewModel = _recuperacaoCreditoApp.SalvarDadosPasso5(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.RecuperacaoCreditoID });

            viewModel = _recuperacaoCreditoApp.ObterParaFinalizar(viewModel.RecuperacaoCreditoID);

            AdicionarRelatorioNaSessao( _recuperacaoCreditoApp.EmitirRelatorioTermoConfissao(viewModel));
            return View("~/Views/RecuperacaoCredito/Passo5/Passo5.cshtml", viewModel);
        }
    }
}