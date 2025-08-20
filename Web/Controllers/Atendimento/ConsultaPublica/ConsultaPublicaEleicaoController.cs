namespace MVC.Controllers.Atendimento.ConsultaPublica
{
    using Application.ViewModel.Eleicao;
    using AutoMapper;
    using Domain.Logic.Entities.Poco.Eleicao;
    using System.Web.Mvc;

    public partial class ConsultaPublicaController
    {
        public ActionResult LocalVotacao()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Eleicao/Local/ConsultaLocalVotacao.cshtml");
        }

        [HttpGet]
        public ActionResult ConsultaLocalVotacao(ConsultaLocalVotacaoViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            var consulta = Mapper.Map<ConsultaLocalVotacao>(viewModel);
            consulta.ValorCaptchaSessao = ValorCaptcha;

            var caderno = _consultaLocalVotacaoApp.ConsultaPulicaLocalVotacao(consulta);

            viewModel = Mapper.Map<ConsultaLocalVotacaoViewModel>(caderno);
            EmiteMensagem(caderno.ObterMensagens(), true);

            return View("~/Views/Atendimento/ConsultaPublica/Eleicao/Local/_ResultadoConsulta.cshtml", viewModel);
        }
    }
}