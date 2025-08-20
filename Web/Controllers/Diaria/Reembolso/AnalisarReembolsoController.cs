namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Reembolso;
    using Application.ViewModel.Diaria.Solicitacao.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("AnalisarReembolso", Controller)]
        public ActionResult AnalisarReembolso(Guid id, int diariaReembolsoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reembolsoApp.ObterParaAnalisarReembolso(id, diariaReembolsoID);
            if (viewModel.EhValido) return View("~/Views/Diaria/Reembolso/Analisar.cshtml", ConfigurarParaAnalisar(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", "DiariaSolicitacao", new { id, urlRetorno = string.Empty, abaAtiva = EAbaPainelVisualizacaoDiaria.Reembolso });
        }

        [HttpPost, PermissaoAcesso("AnalisarReembolso", Controller)]
        public ActionResult AnalisarReembolso(AnalisarReembolsoDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelAnalisar = _reembolsoApp.ObterParaAnalisarReembolso(viewModel.Codigo, viewModel.DiariaReembolsoID);

            viewModel = _reembolsoApp.Analisar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", "DiariaSolicitacao", new { id = viewModel.Codigo, urlRetorno = string.Empty, abaAtiva = EAbaPainelVisualizacaoDiaria.Reembolso });

            viewModel.NumeroProtocoloFormatado = viewModelAnalisar.NumeroProtocoloFormatado;
            viewModel.Beneficiario = viewModelAnalisar.Beneficiario;
            viewModel.NumeroProtocoloReembolsoFormatado = viewModelAnalisar.NumeroProtocoloReembolsoFormatado;
            viewModel.Reembolso = viewModelAnalisar.Reembolso;
            return View("~/Views/Diaria/Reembolso/Analisar.cshtml", ConfigurarParaAnalisar(viewModel));
        }

        private AnalisarReembolsoDiariaViewModel ConfigurarParaAnalisar(AnalisarReembolsoDiariaViewModel viewModel)
        {
            viewModel.Motivos = _diariaMotivoApp.ObterAtivosPorTipoSelectListItem(ETipoDiariaMotivo.Rejeitar_solicitação_de_reembolso);
            return viewModel;
        }
    }
}