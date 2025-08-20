namespace MVC.Controllers.Reuniao.Votacao
{
    using Architecture;
    using Hubs.Reuniao;
    using System;
    using System.Web.Mvc;

    public partial class ReuniaoController
    {
        [HttpGet, PermissaoAcesso("CancelarVotacao", controller)]
        public ActionResult CancelarVotacao(Guid id, int reuniaoVotacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.CancelarVotacao(id, reuniaoVotacaoID, UsuarioLogado);
            if (viewModel.EhValido)
            {
                var hubAcompanharVotacao = new AcompanharVotacaoReuniaoHub();
                hubAcompanharVotacao.iniciarVerificacaoQuorumOuVotacao(viewModel.Codigo);
            }

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/Votacao/_Visualizar.cshtml", ConfigurarGerenciarVotacaoViewModel(viewModel));
        }

        [HttpGet, PermissaoAcesso("CancelarItemVotacao", controller)]
        public ActionResult CancelarItemVotacao(Guid id, int reuniaoVotacaoItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.CancelarItemVotacao(id, reuniaoVotacaoItemID, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/Votacao/_Itens.cshtml", ConfigurarGerenciarVotacaoViewModel(viewModel));
        }
    }
}