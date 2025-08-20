namespace MVC.Controllers.Atendimento.ConsultaPublica
{
    using Application.ViewModel.Art;
    using Application.ViewModel.SistemaLegado.Art.Manutencao;
    using System.Web.Mvc;

    public partial class ConsultaPublicaController
    {
        public ActionResult Art(ConsultaPublicaArtViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Art/ConsultaArt.cshtml", viewModel ?? new ConsultaPublicaArtViewModel());
        }

        [HttpPost]
        public ActionResult PesquisarArt(ConsultaPublicaArtViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel.ValidaConsultaPublica();
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return PartialView("~/Views/Atendimento/ConsultaPublica/Art/_ResultadoConsulta.cshtml", _consultaPublicaArtApp.ConsultarPaginacao(viewModel, UsuarioLogado));
        }

        public ActionResult ArtSistemaLegado(string codigoVerificacao)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Art/SistemaLegado/ConsultaArt.cshtml", new ConsultaPublicaArtSistemaLegadoViewModel { CodigoVerificacao = codigoVerificacao });
        }

        [HttpPost]
        public ActionResult PesquisarArtSistemaLegado(ConsultaPublicaArtSistemaLegadoViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel = _consultaArtSistemaLegadoApp.ObterPorCodigoVerificacaoParaExibicaoNaConsultaPublica(viewModel);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return PartialView("~/Views/Atendimento/ConsultaPublica/Art/SistemaLegado/_ResultadoConsulta.cshtml", viewModel);
        }
    }
}