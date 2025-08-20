namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Relatorios;
    using Application.ViewModel.Diaria.Manutencao.Solicitacao.Demonstrativo;
    using Architecture;
    using System.Web.Mvc;
    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("IndexDemonstrativo", Controller)]
        public ActionResult IndexDemonstrativo()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/Manutencao/Solicitacao/Demonstrativo/Index.cshtml");
        }

        [HttpPost, PermissaoAcesso("IndexDemonstrativo", Controller)]
        public ActionResult ConsultaDemonstrativoDiariaSolicitacaoPaginacao(ConsultaDemonstrativoDiariaSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Diaria/Manutencao/Solicitacao/Demonstrativo/_ResultadoPaginacao.cshtml", ConsultaDemonstrativo(viewModel));
        }

        [PermissaoAcesso("IndexDemonstrativo", Controller)]
        public ActionResult ImprimirDemonstrativo(int pessoaFisicaID, int anoReferencia)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfDemonstrativo", new { pessoaFisicaID = pessoaFisicaID, anoReferencia= anoReferencia })));
        }

        [PermissaoAcesso("IndexDemonstrativo", Controller)]
        public ActionResult ImprimirPdfDemonstrativo(int pessoaFisicaID, int anoReferencia)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return new EmitirRelatorio(_consultaDemonstrativoApp.EmitirRelatorio(pessoaFisicaID, anoReferencia));
        }


        [PermissaoAcesso("IndexDemonstrativoBeneficiario", Controller)]
        public ActionResult IndexDemonstrativoBeneficiario()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/Manutencao/Solicitacao/Demonstrativo/Beneficiario/Index.cshtml");
        }

        [HttpPost, PermissaoAcesso("IndexDemonstrativoBeneficiario", Controller)]
        public ActionResult ConsultaDemonstrativoDiariaSolicitacaoBeneficiarioPaginacao(ConsultaDemonstrativoDiariaSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Diaria/Manutencao/Solicitacao/Demonstrativo/Beneficiario/_ResultadoPaginacao.cshtml", ConsultaDemonstrativoBeneficiario(viewModel));
        }

        [PermissaoAcesso("IndexDemonstrativoBeneficiario", Controller)]
        public ActionResult ImprimirDemonstrativoPorBeneficiario(int anoReferencia)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfDemonstrativoPorBeneficiario", new { anoReferencia= anoReferencia })));
        }

        [PermissaoAcesso("IndexDemonstrativoBeneficiario", Controller)]
        public ActionResult ImprimirPdfDemonstrativoPorBeneficiario(int anoReferencia)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return new EmitirRelatorio(_consultaDemonstrativoApp.EmitirRelatorio(UsuarioLogado.PessoaID, anoReferencia));
        }

        private ConsultaDemonstrativoDiariaSolicitacaoViewModel ConsultaDemonstrativo(ConsultaDemonstrativoDiariaSolicitacaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaDemonstrativoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
        private ConsultaDemonstrativoDiariaSolicitacaoViewModel ConsultaDemonstrativoBeneficiario(ConsultaDemonstrativoDiariaSolicitacaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaDemonstrativoApp.ConsultarPaginacaoPorBeneficiario(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}