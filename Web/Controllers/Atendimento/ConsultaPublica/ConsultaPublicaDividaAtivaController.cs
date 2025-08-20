namespace MVC.Controllers.Atendimento.ConsultaPublica
{
    public partial class ConsultaPublicaController
    {
        //[AllowAnonymous]
        //public ActionResult ConsultaDetalhadaDividaAtivaAdministrativa()
            
        //{
        //    if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

        //    return View("~/Views/Atendimento/ConsultaPublica/DividaAtiva/Administrativa/ConsultaDetalhada.cshtml", new ConsultaPublicaDividaAtivaAdmViewModel());
        //}

        //[HttpPost]
        //[AllowAnonymous]
        //public ActionResult ConsultaDetalhadaDividaAtivaAdministrativa(ConsultaPublicaDividaAtivaAdmViewModel viewModel)
        //{
        //    if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

        //    viewModel = viewModel ?? new ConsultaPublicaDividaAtivaAdmViewModel();
        //    viewModel.ValorCaptchaSessao = ValorCaptcha;
        //    viewModel = _consultaPublicaDividaAtivaAdmApp.ConsultaDetalhadaDividaAdm(viewModel);

        //    EmiteMensagem(viewModel.ObterMensagens());
        //    return PartialView("~/Views/Atendimento/ConsultaPublica/DividaAtiva/Administrativa/_ResultadoConsultaDetalhada.cshtml", viewModel);
        //}


        //[AllowAnonymous]
        //public ActionResult ConsultaDividaAtivaAdministrativa()

        //{
        //    if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

        //    return View("~/Views/Atendimento/ConsultaPublica/DividaAtiva/Administrativa/Consulta.cshtml", new ConsultaPublicaDividaAtivaAdmViewModel());
        //}

        //[HttpPost]
        //[AllowAnonymous]
        //public ActionResult ConsultaDividaAtivaAdministrativa(ConsultaPublicaDividaAtivaAdmViewModel viewModel)
        //{
        //    if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

        //    viewModel = viewModel ?? new ConsultaPublicaDividaAtivaAdmViewModel();
        //    viewModel.ValorCaptchaSessao = ValorCaptcha;
        //    viewModel = _consultaPublicaDividaAtivaAdmApp.ConsultaDividaAdm(viewModel);

        //    EmiteMensagem(viewModel.ObterMensagens());
        //    return PartialView("~/Views/Atendimento/ConsultaPublica/DividaAtiva/Administrativa/_ResultadoConsulta.cshtml", viewModel);
        //}

    }
}