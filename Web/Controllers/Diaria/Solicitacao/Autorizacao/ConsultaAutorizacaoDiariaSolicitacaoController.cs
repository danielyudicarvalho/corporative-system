namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Solicitacao.Autorizacao;
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("Autorizacao", Controller)]
        public ActionResult Autorizacao()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewAutorizador = _autorizadorApp.VerificaSeUsuarioLogadoPodeAutorizarDiaria(UsuarioLogado);
            if (viewAutorizador.EhValido)
            {
                var viewModel = ConsultaAutorizacao(new AutorizacaoDiariaSolicitacaoViewModel(_diariaMotivoApp.ObterAtivosPorTipoSelectListItem(ETipoDiariaMotivo.Indeferir_solicitação_de_diária),
                    _diariaMotivoApp.ObterAtivosPorTipoSelectListItem(ETipoDiariaMotivo.Indeferir_solicitação_de_reembolso)));
                return View("~/Views/Diaria/Solicitacao/Autorizacao/Index.cshtml", viewModel);
            }

            EmiteMensagem(viewAutorizador.ObterMensagens());
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("Autorizacao", Controller)]
        public ActionResult ConsultaAutorizacaoPaginacao(AutorizacaoDiariaSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Diaria/Solicitacao/Autorizacao/_ResultadoPaginacao.cshtml", ConsultaAutorizacao(viewModel));
        }

        private AutorizacaoDiariaSolicitacaoViewModel ConsultaAutorizacao(AutorizacaoDiariaSolicitacaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.Solicitacoes.Clear();
            viewModel = _consultaDiariaAutorizacaoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.Reembolsos.Clear();
            viewModel = _consultaDiariaAutorizacaoReembolsoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}