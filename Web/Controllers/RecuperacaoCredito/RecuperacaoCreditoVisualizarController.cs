namespace MVC.Controllers.RecuperacaoCredito
{
    using Application.ViewModel.RecuperacaoCredito.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class RecuperacaoCreditoController
    {
        private const string processoAdministrativoController = "ProcessoAdministrativo";

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _recuperacaoCreditoApp.ObterParaVisualizarVerificandoSePodeAcessarInformacao(id, UsuarioLogado);
            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/RecuperacaoCredito/Visualizar/Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModel));
        }

        [PermissaoAcesso("GerarBoletoPorParcela", controller)]
        public ActionResult GerarBoletoPorParcela(int id, int numeroParcela)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _recuperacaoCreditoApp.GerarBoletoPorParcela(id, numeroParcela, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            viewModel = ConfigurarViewModelVisualizacao(viewModel);
            viewModel.AbaAtivaPainelVisualizacao = EAbaPainelVisualizacaoRecuperacaoCredito.Parcelamento;
            return PartialView("~/Views/RecuperacaoCredito/Visualizar/_Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("GerarBoletoResidual", controller)]
        public ActionResult GerarBoletoResidual(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _recuperacaoCreditoApp.GerarBoletoResidual(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            viewModel = ConfigurarViewModelVisualizacao(viewModel);
            viewModel.AbaAtivaPainelVisualizacao = EAbaPainelVisualizacaoRecuperacaoCredito.Parcelamento;
            return PartialView("~/Views/RecuperacaoCredito/Visualizar/_Visualizar.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Gerar2ViaBoletoResidual", controller)]
        public ActionResult Gerar2ViaBoletoResidual(Gerar2BoletoResidualViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _recuperacaoCreditoApp.Gerar2ViaBoletoResidual(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());

            var viewModelVisualizar = _recuperacaoCreditoApp.ObterParaVisualizarVerificandoSePodeAcessarInformacao(viewModel.RecuperacaoCreditoAnuidadeID,UsuarioLogado);

            viewModelVisualizar = ConfigurarViewModelVisualizacao(viewModelVisualizar);
            viewModelVisualizar.AbaAtivaPainelVisualizacao = EAbaPainelVisualizacaoRecuperacaoCredito.Parcelamento;
            return PartialView("~/Views/RecuperacaoCredito/Visualizar/_Visualizar.cshtml", viewModelVisualizar);
        }


        [PermissaoAcesso("BaixarParcelaManual", controller)]
        public ActionResult BaixarParcelaManual(int id, int numeroParcela)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _recuperacaoCreditoApp.BaixarParcelaManual(id, numeroParcela, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            viewModel = ConfigurarViewModelVisualizacao(viewModel);
            viewModel.AbaAtivaPainelVisualizacao = EAbaPainelVisualizacaoRecuperacaoCredito.Parcelamento;
            return PartialView("~/Views/RecuperacaoCredito/Visualizar/_Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("EncaminharParaDividaAtiva", controller)]
        public ActionResult EncaminharParaDividaAtiva(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _recuperacaoCreditoApp.EncaminharParaDividaAtiva(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens(),true);
            return PartialView("~/Views/RecuperacaoCredito/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModel));
        }

        [PermissaoAcesso("EncaminharParaDividaAtiva", controller)]
        public ActionResult AtivarAposEncaminharParaDividaAtiva(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _recuperacaoCreditoApp.AtivarAposEncaminharParaDividaAtiva(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens(),true);
            return PartialView("~/Views/RecuperacaoCredito/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModel));
        }

        private VisualizarRecuperacaoCreditoViewModel ConfigurarViewModelVisualizacao(VisualizarRecuperacaoCreditoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(processoAdministrativoController));
            return viewModel;
        }
    }
}