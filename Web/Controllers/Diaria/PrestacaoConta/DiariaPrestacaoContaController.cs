namespace MVC.Controllers.Diaria.PrestacaoConta
{
    using Application.Interfaces.Modules.Diaria;
    using Application.Interfaces.Modules.Diaria.PrestacaoConta;
    using Application.ViewModel.Diaria.PrestacaoConta;
    using Application.ViewModel.Diaria.Solicitacao.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Web.Mvc;
    public partial class DiariaPrestacaoContaController : BaseController
    {
        private const string controller = "DiariaPrestacaoConta";
        private readonly IConsultaDiariaPrestacaoContaAguardandoAnaliseApplication _consultaAguardandoAnaliseApp;
        private readonly IConsultaBeneficiarioSolicitacaoDiariaAguardandoPrestarContasApplication _consultaBeneficiarioAguardandoPrestarContasApp;
        private readonly IDiariaPrestacaoContaApplication _prestacaoContaApp;
        private readonly IDiariaMotivoApplication _diariaMotivoApp;
        private readonly IConsultaConferenciaDiariaPrestacaoContaApplication consultaConferenciaDiariaPrestacaoContaApp;

        public DiariaPrestacaoContaController(IConsultaDiariaPrestacaoContaAguardandoAnaliseApplication consultaAguardandoAnaliseApp, IDiariaPrestacaoContaApplication prestacaoContaApp,
            IDiariaMotivoApplication diariaMotivoApp, IConsultaBeneficiarioSolicitacaoDiariaAguardandoPrestarContasApplication consultaBeneficiarioSolicitacaoDiariaAguardandoPrestarContasApp, IConsultaConferenciaDiariaPrestacaoContaApplication consultaConferenciaDiariaPrestacaoContaApp)
        {
            _consultaAguardandoAnaliseApp = consultaAguardandoAnaliseApp;
            _prestacaoContaApp = prestacaoContaApp;
            _diariaMotivoApp = diariaMotivoApp;
            _consultaBeneficiarioAguardandoPrestarContasApp = consultaBeneficiarioSolicitacaoDiariaAguardandoPrestarContasApp;
            this.consultaConferenciaDiariaPrestacaoContaApp = consultaConferenciaDiariaPrestacaoContaApp;
        }

        [PermissaoAcesso("Analisar", controller)]
        public ActionResult Analisar(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _prestacaoContaApp.ObterParaAnalisarPrestacaoConta(id);
            if (viewModel.EhValido) return View("~/Views/Diaria/PrestacaoConta/Analisar.cshtml", ConfigurarParaAnalisar(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", "DiariaSolicitacao", new { id, urlRetorno = string.Empty, abaAtiva = EAbaPainelVisualizacaoDiaria.Prestação_de_Contas });
        }

        [HttpPost, PermissaoAcesso("Analisar", controller)]
        public ActionResult Analisar(AnalisarPrestacaoContaDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.AdicionarRelatorio(new EmitirRelatorio(_prestacaoContaApp.EmitirRelatorioDeViagem(viewModel.DiariaSolicitacaoID)).ObtemRelatorioBinario());
            
            viewModel = _prestacaoContaApp.Analisar(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", "DiariaSolicitacao", new { id = viewModel.Codigo, urlRetorno = string.Empty, abaAtiva = EAbaPainelVisualizacaoDiaria.Prestação_de_Contas });

            var viewModelAnalisar = _prestacaoContaApp.ObterParaAnalisarPrestacaoConta(viewModel.Codigo);

            viewModel.NumeroProtocoloFormatado = viewModelAnalisar.NumeroProtocoloFormatado;
            viewModel.Beneficiario = viewModelAnalisar.Beneficiario;
            viewModel.PrestacaoContaValida = viewModelAnalisar.PrestacaoContaValida;
            return View("~/Views/Diaria/PrestacaoConta/Analisar.cshtml", ConfigurarParaAnalisar(viewModel));
        }

        private AnalisarPrestacaoContaDiariaViewModel ConfigurarParaAnalisar(AnalisarPrestacaoContaDiariaViewModel viewModel)
        {
            viewModel.Motivos = _diariaMotivoApp.ObterAtivosPorTipoSelectListItem(ETipoDiariaMotivo.Rejeitar_prestação_de_conta);
            return viewModel;
        }
    }
}