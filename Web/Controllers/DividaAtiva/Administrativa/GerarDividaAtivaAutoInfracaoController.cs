namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa;
    using Application.ViewModel.Processo.AutoInfracao;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities;
    using System.Linq;
    using System.Web.Mvc;
    using static System.DateTime;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("ProcessosAIAguardandoGeracaoDividaAtiva", controller)]
        public ActionResult ProcessosAIAguardandoGeracaoDividaAtiva()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/DividaAtiva/Administrativa/AutoInfracao/Processo/ProcessosAguardandoGeracao.cshtml");
        }

        [HttpPost, PermissaoAcesso("ProcessosAIAguardandoGeracaoDividaAtiva", controller)]
        public ActionResult ConsultaProcessosAIAguardandoGeracaoDividaAtivaPaginacao(ProcessoAIParaGeracaoDividaAtivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/DividaAtiva/Administrativa/AutoInfracao/Processo/_ResultadoPesquisa.cshtml", Consulta(viewModel));
        }

        [PermissaoAcesso("GerarProcessoDividaAtivaAI", controller)]
        public ActionResult GerarProcessoDividaAtivaAI(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _gerarProcessoDividaAtivaAutoInfracaoApp.ObterParaGerarProcessoDividaAtivaOuDevolverParaInstrucao(id);
            if (viewModel.EhValido) return View("~/Views/DividaAtiva/Administrativa/AutoInfracao/GerarProcesso.cshtml", ConfigurarParaGerarProcessoDividaAtivaAI(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("ProcessosAIAguardandoGeracaoDividaAtiva");
        }

        [HttpPost, PermissaoAcesso("GerarProcessoDividaAtivaAI", controller)]
        public ActionResult GerarProcessoDividaAtivaAI(GerarProcessoDividaAtivaAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _gerarProcessoDividaAtivaAutoInfracaoApp.Gerar(viewModel, UsuarioLogado);
            if (viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("ProcessosAIAguardandoGeracaoDividaAtiva");
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return View("~/Views/DividaAtiva/Administrativa/AutoInfracao/GerarProcesso.cshtml", ConfigurarParaGerarProcessoDividaAtivaAI(viewModel));
        }

        [PermissaoAcesso("GerarProcessoDividaAtivaAI", controller)]
        public JsonResult CalcularValoresDataPrescricaoDividaAtivaAI(string dataTermoInicial, string dataAutuacao, string valorMulta)
        {
            var valoresDataPrescricaoDividaAtivaViewModel = _gerarProcessoDividaAtivaAutoInfracaoApp.CalcularValoresDataPrescricaoDividaAtiva(dataTermoInicial.StrToDateTimeNull() ?? MinValue, dataAutuacao.StrToDateTimeNull() ?? MinValue, valorMulta.StrToDecimalNull() ?? 0);

            return Json(new
            {
                valoresDataPrescricaoDividaAtivaViewModel.EhValido,
                Mensagem = valoresDataPrescricaoDividaAtivaViewModel.ObterMensagensPorExtenso(),
                ValorAtualizado = valoresDataPrescricaoDividaAtivaViewModel.ValorDevido.ToString("C"),
                DataPrescricao = valoresDataPrescricaoDividaAtivaViewModel.DataPrescricao.ToShortDateString(),
                DataInicioJuros = valoresDataPrescricaoDividaAtivaViewModel.DataInicioJuros.ToShortDateString()
            }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("GerarProcessoDividaAtivaAI", controller)]
        public ActionResult DevolverParaInstrucao(AtualizarSituacaoProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAutoInfracaoApp.DevolverParaInstrucao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return viewModel.EhValido ? RedirectToAction("ProcessosAIAguardandoGeracaoDividaAtiva") : RedirectToAction("GerarProcessoDividaAtivaAI", new { id = viewModel.ProcessoAutoInfracaoID });
        }

        [PermissaoAcesso("GerarProcessoDividaAtivaAI", controller)]
        public JsonResult ObterMotivosDevolvidoPelaDividaAtiva()
        {
            return Json(_processoMotivoApp.ObterAtivosPorSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA).AsEnumerable().Select(x => new Select2 { id = x.ProcessoMotivoID, text = x.Descricao }), JsonRequestBehavior.AllowGet);
        }

        private ProcessoAIParaGeracaoDividaAtivaViewModel Consulta(ProcessoAIParaGeracaoDividaAtivaViewModel viewModel)
        {
            viewModel = _consultaProcessosAIAguardandoGeracaoDividaAtivaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
        private GerarProcessoDividaAtivaAIViewModel ConfigurarParaGerarProcessoDividaAtivaAI(GerarProcessoDividaAtivaAIViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAutoInfracao"));
            return viewModel;
        }
    }
}