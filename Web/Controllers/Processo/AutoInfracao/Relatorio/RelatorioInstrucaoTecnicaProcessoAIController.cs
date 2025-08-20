namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao.Relatorio;
    using Architecture;
    using System;
    using System.Web.Mvc;
    public partial class ProcessoAutoInfracaoController
    {
        [PermissaoAcesso("RelatorioPrazoInstrucaoTecnica", _controller)]
        public ActionResult RelatorioPrazoInstrucaoTecnica()
        {
            if (!UsuarioEstaLogado || !UsuarioLogado.EhFuncionarioDoCrea) return RedirectToAction("UsuarioNaoEstaLogado");
            var viewModel = new RelatorioInstrucaoTecnicaProcessoAIViewModel();

            return View("~/Views/Processo/AutoInfracao/Relatorio/PrazoRelatoInstrucao.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("RelatorioPrazoInstrucaoTecnica", _controller)]
        public ActionResult RelatorioPrazoInstrucaoTecnica(RelatorioInstrucaoTecnicaProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado || !UsuarioLogado.EhFuncionarioDoCrea) return RedirectToAction("UsuarioNaoEstaLogado");

            LimparRelatorioDaSessao();
            if (!viewModel.EstadoValido()) return AlertErro(viewModel.ObterMensagens());

            AdicionarRelatorioNaSessao( _processoAutoInfracaoApp.EmitirRelatorioPrazoRelatoInstrucaoTecnica(viewModel, UsuarioLogado));
            return PartialView("_ImprimirRelatorio");
        }

        [PermissaoAcesso("RelatorioPrazoInstrucaoTecnica", _controller)]
        public JsonResult ObterProfissionaisRelatoresDeInstrucaoTecnicaNoPeriodoSelect2(string dataInicial, string dataFinal)
        {
            return Json(_profissionalSistemaApp.ObterProfissionaisRelatoresDeInstrucaoTecnicaNoPeriodo(Convert.ToDateTime(dataInicial), Convert.ToDateTime(dataFinal)), JsonRequestBehavior.AllowGet);
        }
    }
}