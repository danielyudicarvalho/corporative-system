namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Solicitacao.Autorizacao;
    using Architecture;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [HttpPost, PermissaoAcesso("Autorizacao", Controller)]
        public ActionResult Autorizar(AutorizacaoDiariaSolicitacaoViewModel viewModel)
        {
            viewModel.SolicitacoesSelecionadas.ToList().ForEach(s => s.AdicionarRelatorio(new EmitirRelatorio(_diariaSolicitacaoApp.EmitirRelatorioSolicitacao(s.DiariaSolicitacaoID, UsuarioLogado)).ObtemRelatorioBinario()));
            viewModel = _diariaSolicitacaoApp.Autorizar(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Autorizacao/_ResultadoPaginacao.cshtml", ConsultaAutorizacao(viewModel));
        }

        [HttpPost, PermissaoAcesso("Autorizacao", Controller)]
        public ActionResult AutorizarBloqueada(AutorizarIndeferirDiariaSolicitacaoViewModel viewModel)
        {
            viewModel.AdicionarRelatorio(new EmitirRelatorio(_diariaSolicitacaoApp.EmitirRelatorioSolicitacao(viewModel, UsuarioLogado)).ObtemRelatorioBinario());
            viewModel = _diariaSolicitacaoApp.Autorizar(viewModel,WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Autorizacao/_ResultadoPaginacao.cshtml", ConsultaAutorizacao(new AutorizacaoDiariaSolicitacaoViewModel()));
        }

        [HttpPost, PermissaoAcesso("Autorizacao", Controller)]
        public ActionResult Indeferir(AutorizarIndeferirDiariaSolicitacaoViewModel viewModel)
        {
            viewModel = _diariaSolicitacaoApp.Indeferir(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Autorizacao/_ResultadoPaginacao.cshtml", ConsultaAutorizacao(new AutorizacaoDiariaSolicitacaoViewModel()));
        }

        [HttpPost, PermissaoAcesso("Autorizacao", Controller)]
        public ActionResult AutorizarReembolso(AutorizacaoDiariaSolicitacaoViewModel viewModel)
        {
            viewModel = _reembolsoApp.Autorizar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Autorizacao/_ResultadoPaginacao.cshtml", ConsultaAutorizacao(viewModel));
        }

        [HttpPost, PermissaoAcesso("Autorizacao", Controller)]
        public ActionResult IndeferirReembolso(IndeferirDiariaReembolsoViewModel viewModel)
        {
            viewModel = _reembolsoApp.Indeferir(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Autorizacao/_ResultadoPaginacao.cshtml", ConsultaAutorizacao(new AutorizacaoDiariaSolicitacaoViewModel()));
        }
    }
}