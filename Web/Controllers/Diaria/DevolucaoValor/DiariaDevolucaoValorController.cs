namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Solicitacao.Visualizar;
    using Architecture;
    using System;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("CancelarSolicitacaoDevolucaoValor", Controller)]
        public ActionResult CancelarSolicitacaoDevolucaoValor(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _devolucaoValorApp.CancelarSolicitacaoDevolucaoValor(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModel, EAbaPainelVisualizacaoDiaria.Devolução_De_Valor));
        }
    }
}