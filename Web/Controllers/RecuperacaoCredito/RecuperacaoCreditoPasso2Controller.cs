namespace MVC.Controllers.RecuperacaoCredito
{
    using Application.ViewModel.RecuperacaoCredito.Passo2;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using System.Web.Mvc;

    public partial class RecuperacaoCreditoController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo2(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _recuperacaoCreditoApp.ObterParaInformarDadosDivida(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/RecuperacaoCredito/Passo2/Passo2.cshtml", ConfigurarViewModelPasso2(viewModel));
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo2(RecuperacaoCreditoPasso2ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _recuperacaoCreditoApp.SalvarDadosPasso2(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Passo3", new { id = viewModel.RecuperacaoCreditoID });

            return View("~/Views/RecuperacaoCredito/Passo2/Passo2.cshtml", ConfigurarViewModelPasso2(viewModel));
        }

        [HttpPost, PermissaoAcesso("Inserir", controller), ValidateInput(false)]
        public ActionResult AdicionarDividaAtiva(RecuperacaoCreditoDividaAtivaPasso2ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelRecuperacaoCredito = _recuperacaoCreditoApp.AdicionarDividaAtiva(viewModel, UsuarioLogado);
            if (!viewModelRecuperacaoCredito.EhValido) return AlertErro(viewModelRecuperacaoCredito.ObterMensagens());

            EmiteMensagem(viewModelRecuperacaoCredito.ObterMensagens());
            return PartialView("~/Views/RecuperacaoCredito/Passo2/DividaAtiva/_DividasAtivas.cshtml", viewModelRecuperacaoCredito);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult ExcluirDividaAtiva(int id, int recuperacaoCreditoDividaAtivaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelRecuperacaoCredito = _recuperacaoCreditoApp.ExcluirDividaAtiva(id, recuperacaoCreditoDividaAtivaID, UsuarioLogado);
            EmiteMensagem(viewModelRecuperacaoCredito.ObterMensagens());
            return PartialView("~/Views/RecuperacaoCredito/Passo2/DividaAtiva/_DividasAtivas.cshtml", viewModelRecuperacaoCredito);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarParcelasTermoConfissao(RecuperacaoCreditoPasso2ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/RecuperacaoCredito/Passo2/TermoConfissao/_ParcelasTermoConfissao.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarViewTermoConfissao()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/RecuperacaoCredito/Passo2/TermoConfissao/_ComTermoConfissao.cshtml", new RecuperacaoCreditoPasso2ViewModel());
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterValoresParcela(RecuperacaoCreditoParcelaTermoPasso2ViewModel viewModel)
        {
            viewModel = _recuperacaoCreditoApp.ObterValoresParcelaTermoConfissao(viewModel);
            return Json(new
            {
                viewModel.EhValido,
                Mensagem = viewModel.ObterMensagensPorExtenso(),
                ValorINPC = viewModel.ValorINPC.ToString("C"),
                ValorJurosMora = viewModel.ValorJurosMora.ToString("C"),
                ValorAtualDevido = viewModel.ValorAtualDevido.ToString("C")
            }, JsonRequestBehavior.AllowGet);
        }

        private RecuperacaoCreditoPasso2ViewModel ConfigurarViewModelPasso2(RecuperacaoCreditoPasso2ViewModel viewModel)
        {
            if (viewModel.TipoDividaRecuperacaoCreditoValorID != ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração) return viewModel;

            viewModel.Penalidades = _penalidadeApp.ObterAtivas();
            return viewModel;
        }
    }
}