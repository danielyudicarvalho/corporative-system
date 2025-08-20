namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.DevolucaoValor;
    using Application.ViewModel.Diaria.Solicitacao.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("SolicitarDevolucaoValor", Controller)]
        public ActionResult SolicitarDevolucaoValor(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _devolucaoValorApp.ObterParaSolicitarDevolucaoValor(id);
            if (viewModel.EhValido) return View("~/Views/Diaria/DevolucaoValor/Solicitar.cshtml", ConfigurarParaSolicitarDevolucaoValor(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", "DiariaSolicitacao", new { id, urlRetorno = string.Empty, abaAtiva = EAbaPainelVisualizacaoDiaria.Devolução_De_Valor });
        }

        [HttpPost, PermissaoAcesso("SolicitarDevolucaoValor", Controller)]
        public ActionResult SolicitarDevolucaoValor(SolicitarDevolucaoValorDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _devolucaoValorApp.SolicitarDevolucaoValor(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", "DiariaSolicitacao", new { id = viewModel.Codigo, urlRetorno = string.Empty, abaAtiva = EAbaPainelVisualizacaoDiaria.Devolução_De_Valor });

            return View("~/Views/Diaria/DevolucaoValor/Solicitar.cshtml", ConfigurarParaSolicitarDevolucaoValor(viewModel));
        }

        private SolicitarDevolucaoValorDiariaViewModel ConfigurarParaSolicitarDevolucaoValor(SolicitarDevolucaoValorDiariaViewModel viewModel)
        {
            viewModel.Motivos = _diariaMotivoApp.ObterAtivosPorTipoSelectListItem(ETipoDiariaMotivo.Solicitação_de_devolução_de_valores);
            return viewModel;
        }
    }
}