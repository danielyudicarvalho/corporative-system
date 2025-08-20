namespace MVC.Controllers.Reuniao.Votacao
{
    using Application.ViewModel.Reuniao.Votacao;
    using Architecture;
    using Hubs.Reuniao;
    using System;
    using System.Web.Mvc;

    public partial class ReuniaoController
    {
        [HttpPost, PermissaoAcesso("VerificacaoQuorum", controller)]
        public ActionResult IniciarVerificacaoQuorum(Guid codigo)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.IniciarVerificacaoQuorum(codigo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens(), true);
            if (viewModel.EhValido)
            {
                var hubAcompanharVotacao = new AcompanharVotacaoReuniaoHub();
                hubAcompanharVotacao.iniciarVerificacaoQuorumOuVotacao(viewModel.Codigo);
            }
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }

        [HttpPost, PermissaoAcesso("VerificacaoQuorum", controller)]
        public ActionResult EncerrarVerificacaoQuorum(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.EncerrarVerificacaoQuorum(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }

        [PermissaoAcesso("ConfirmarPresenca", controller)]
        public ActionResult ConfirmarPresenca(ConfirmarPresencaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _reuniaoApp.ConfirmarPresenca(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            var hubAcompanharVotacao = new AcompanharVotacaoReuniaoHub();
            hubAcompanharVotacao.presencaParticipanteRealizada(viewModel.Codigo, viewModel.CodigoParticipante);
            return Json(viewModel.ObterMensagensPorExtenso(), JsonRequestBehavior.AllowGet);
        }
    }
}