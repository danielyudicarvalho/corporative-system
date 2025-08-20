namespace MVC.Controllers.Atendimento.ConsultaPublica
{
    using Application.ViewModel.Processo.AutoInfracao;
    using Application.ViewModel.Processo.AutoInfracao.ApresentarRecurso;
    using System.Web.Mvc;

    public partial class ConsultaPublicaController
    {
        [AllowAnonymous]
        public ActionResult InformarNumeroProtocoloAI()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Processo/AutoInfracao/ApresentarRecurso/InformarNumeroProtocolo.cshtml");
        }

        [HttpPost, AllowAnonymous]
        public ActionResult InformarNumeroProtocoloAI(InformarNumeroProtocoloProcessoAIViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel.ValidarCaptcha(viewModel.ValorCaptcha);
            if (viewModel.EhValido) return RedirectToAction("ApresentarRecursoExterno", "ProcessoAutoInfracao", new { id = viewModel.ProcessoAutoInfracaoID, viewModel.NumeroProtocolo, viewModel.CpfCnpj });

            EmiteMensagem(viewModel.ObterMensagens());
            return View("~/Views/Atendimento/ConsultaPublica/Processo/AutoInfracao/ApresentarRecurso/InformarNumeroProtocolo.cshtml", viewModel);
        }

        [AllowAnonymous]
        public ActionResult PesquisarProtocoloAI(InformarNumeroProtocoloProcessoAIViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel.ValidarCaptcha(viewModel.ValorCaptcha);
            if (viewModel.EhValido)
            {
                viewModel.ProcessoAutoInfracao = _processoAutoInfracaoApp.ObterParaApresentarRecurso(viewModel.NumeroProtocolo, viewModel.CpfCnpj, null);
                viewModel.ProcessoAutoInfracaoID = viewModel.ProcessoAutoInfracao.ProcessoAutoInfracaoID;
                EmiteMensagem(viewModel.ProcessoAutoInfracao.ObterMensagens());
            }
            else
                EmiteMensagem(viewModel.ObterMensagens());

            return PartialView("~/Views/Atendimento/ConsultaPublica/Processo/AutoInfracao/ApresentarRecurso/_ResultadoPesquisaProtocolo.cshtml", viewModel);
        }

        //public ActionResult ConsultaDetalhadaProcessoAI()
        //{
        //    if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

        //    return View("~/Views/Atendimento/ConsultaPublica/Processo/AutoInfracao/ConsultaDetalhada.cshtml", new ConsultaPublicaProcessoAIViewModel());
        //}

        //[HttpPost]
        //public ActionResult ConsultaDetalhadaProcessoAI(ConsultaPublicaProcessoAIViewModel viewModel)
        //{
        //    if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

        //    viewModel = viewModel ?? new ConsultaPublicaProcessoAIViewModel();
        //    viewModel.ValorCaptchaSessao = ValorCaptcha;
        //    viewModel = _consultaPublicaProcessoAIApp.ConsultaDetalhadaProcessoAI(viewModel);
        //    EmiteMensagem(viewModel.ObterMensagens());
        //    return PartialView("~/Views/Atendimento/ConsultaPublica/Processo/AutoInfracao/_ResultadoConsultaDetalhada.cshtml", viewModel);
        //}

        public ActionResult ConsultaProcessoAI()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Processo/AutoInfracao/Consulta.cshtml", new ConsultaPublicaProcessoAIViewModel());
        }

        [HttpPost]
        public ActionResult ConsultaProcessoAI(ConsultaPublicaProcessoAIViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            viewModel = viewModel ?? new ConsultaPublicaProcessoAIViewModel();
            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel = _consultaPublicaProcessoAIApp.ConsultaProcessoAI(viewModel);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Atendimento/ConsultaPublica/Processo/AutoInfracao/_ResultadoConsulta.cshtml", viewModel);
        }
    }
}