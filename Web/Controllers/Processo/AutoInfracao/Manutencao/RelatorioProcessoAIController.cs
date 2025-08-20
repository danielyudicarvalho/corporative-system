namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao.Relatorio;
    using Architecture;
    using System;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {

        [PermissaoAcesso("RelatorioProcessoPrazoRelatoRelator", _controller)]
        public ActionResult RelatorioProcessoPrazoRelatoRelator()
        {
            if (!UsuarioEstaLogado || !UsuarioLogado.EhFuncionarioDoCrea) return RedirectToAction("UsuarioNaoEstaLogado");
            var viewModel = new ProcessoAIRelatadoViewModel(UsuarioLogado);
            if (!viewModel.EhConselheiro) viewModel.Relatores = _profissionalSistemaApp.ObterProfissionaisRelatoresQuePossuamProcessosAiRelatados();

            return View("~/Views/Processo/AutoInfracao/Relatorio/PrazoRelatoRelator.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("RelatorioProcessoPrazoRelatoRelator", _controller)]
        public ActionResult RelatorioProcessoPrazoRelatoRelator(ProcessoAIRelatadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado || !UsuarioLogado.EhFuncionarioDoCrea) return RedirectToAction("UsuarioNaoEstaLogado");

            LimparRelatorioDaSessao();
            if (!viewModel.EstadoValido()) return AlertErro(viewModel.ObterMensagens());

            AdicionarRelatorioNaSessao(_processoAutoInfracaoApp.EmitirRelatorioPrazoRelatoRelator(viewModel, UsuarioLogado));
            return PartialView("_ImprimirRelatorio");
        }

        [PermissaoAcesso("RelatorioProcessoPrazoRelato", _controller)]
        public ActionResult RelatorioProcessoPrazoRelato()
        {
            if (!UsuarioEstaLogado || !UsuarioLogado.EhFuncionarioDoCrea) return RedirectToAction("UsuarioNaoEstaLogado");
            var viewModel = new ProcessoAIRelatadoViewModel(UsuarioLogado);

            return View("~/Views/Processo/AutoInfracao/Relatorio/PrazoRelato.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("RelatorioProcessoPrazoRelato", _controller)]
        public ActionResult RelatorioProcessoPrazoRelato(ProcessoAIRelatadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado || !UsuarioLogado.EhFuncionarioDoCrea) return RedirectToAction("UsuarioNaoEstaLogado");

            LimparRelatorioDaSessao();
            if (!viewModel.EstadoValido()) return AlertErro(viewModel.ObterMensagens());

            AdicionarRelatorioNaSessao( _processoAutoInfracaoApp.EmitirRelatorioPrazoRelato(viewModel, UsuarioLogado));
            return PartialView("_ImprimirRelatorio");
        }

        [PermissaoAcesso("RelatorioProcessoPrazoRelato", _controller)]
        public JsonResult ObterProfissionaisRelatoresQuePossuamProcessosAiRelatadosNoPeriodoSelect2(string dataInicial, string dataFinal)
        {
            return Json(_profissionalSistemaApp.ObterProfissionaisRelatoresQuePossuamProcessosAiRelatadosNoPeriodo(Convert.ToDateTime(dataInicial), Convert.ToDateTime(dataFinal)), JsonRequestBehavior.AllowGet);
        }
    }
}