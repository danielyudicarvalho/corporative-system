namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.DevolucaoValor;
    using Application.ViewModel.Diaria.Solicitacao.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities;
    using System;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("AnalisarDevolucaoValor", Controller)]
        public ActionResult DeferirDevolucaoValor(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _devolucaoValorApp.DeferirDevolucaoValor(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(_diariaSolicitacaoApp.ObterParaVisualizar(viewModel.Id), EAbaPainelVisualizacaoDiaria.Devolução_De_Valor));
        }

        [HttpPost, PermissaoAcesso("AnalisarDevolucaoValor", Controller)]
        public ActionResult RejeitarDevolucaoValor(RejeitarDevolucaoValorDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");


            viewModel = _devolucaoValorApp.RejeitarDevolucaoValor(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(_diariaSolicitacaoApp.ObterParaVisualizar(viewModel.Id), EAbaPainelVisualizacaoDiaria.Devolução_De_Valor));
        }

        [HttpGet, PermissaoAcesso("AnalisarDevolucaoValor", Controller)]
        public JsonResult ObterMotivosRejeicaoDevolucaoValorSelect2()
        {
            return Json(_diariaMotivoApp.ObterAtivosPorTipoSelectListItem(ETipoDiariaMotivo.Rejeitar_devolução_de_valores).Select(x => new Select2(x.Value, x.Text)), JsonRequestBehavior.AllowGet);
        }
    }
}