namespace MVC.Controllers.Atendimento.ConsultaPublica
{
    using System.Web.Mvc;
    using Application.ViewModel.Receituario.ConsultaPublica;

    public partial class ConsultaPublicaController
    {
        [HttpGet]
        public ActionResult ReceitaAgronomica()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Receituario/Receita/ConsultaReceitaAgronomica.cshtml", new ConsultaPublicaReceitaAgronomicaViewModel());
        }

        [HttpPost]
        public ActionResult ConsultaReceitaAgronomica(ConsultaPublicaReceitaAgronomicaViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            if (viewModel == null) return RedirectToAction("ReceitaAgronomica");

            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel.ValidarCaptcha(viewModel.ValorCaptcha);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            viewModel = _consultaPublicaReceitaAgronomicaApp.ConsultarReceita(viewModel);

            return View("~/Views/Atendimento/ConsultaPublica/Receituario/Receita/_ResultadoConsulta.cshtml", viewModel);
        }
    }
}