namespace MVC.Controllers.RecuperacaoCredito
{
    using Application.ViewModel.RecuperacaoCredito.Passo3;
    using Architecture;
    using System.Web.Mvc;

    public partial class RecuperacaoCreditoController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo3(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _recuperacaoCreditoApp.ObterParaInformarDadosParcelamento(id);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/RecuperacaoCredito/Passo3/Passo3.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo3(RecuperacaoCreditoPasso3ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _recuperacaoCreditoApp.SalvarDadosPasso3(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Passo4", new { id = viewModel.RecuperacaoCreditoID });

            return View("~/Views/RecuperacaoCredito/Passo3/Passo3.cshtml",viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarParcelamento(RecuperacaoCreditoPasso3ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _recuperacaoCreditoApp.CarregarParcelamento(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/RecuperacaoCredito/Passo3/_Parcelas.cshtml", viewModel);
        }
    }
}