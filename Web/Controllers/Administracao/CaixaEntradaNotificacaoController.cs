namespace MVC.Controllers.Administracao
{
    using System.Collections.Generic;
    using Business.Logic.Administracao.Notificacao;
    using System.Web.Mvc;
    using Application.ViewModel.Administracao.Notificacao;
    [Authorize]
    public partial class NotificacaoController 
    {
       public ActionResult Entrada(int? id)
        {

            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (id != null)
                AtualizarNotificacaoLida((int)id);

            var viewModel = new ConsultaNotificacaoViewModel {TipoPublicacao = retornaETipoPublicacaoAplicacao(), NotificacaoID = id ?? 0};

            viewModel = caixaEntradaApp.ConsultarPaginacao(viewModel, UsuarioLogado);

            return View("~/Views/Administracao/Notificacao/Entrada.cshtml", viewModel);
        }

        public ActionResult ConsultaCaixaEntradaPaginacao(ConsultaNotificacaoViewModel viewModel)
        {
            viewModel.TipoPublicacao = retornaETipoPublicacaoAplicacao();
            viewModel = caixaEntradaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            return PartialView("~/Views/Administracao/Notificacao/_GridNotificacaoEntrada.cshtml", viewModel);
        }

        public PartialViewResult Remover(int id)
        {
            if (!UsuarioEstaLogado) return null;
            
            ExcluiNotificacao(id);

            var viewModel = new ConsultaNotificacaoViewModel { TipoPublicacao = retornaETipoPublicacaoAplicacao()};

            viewModel = caixaEntradaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            EmiteMensagem(true);

            return PartialView("~/Views/Administracao/Notificacao/_GridNotificacaoEntrada.cshtml", viewModel);
        }

        public PartialViewResult ExculirNtoificacoes(List<int> ids)
        {
            if (!UsuarioEstaLogado) return null;

            foreach (var id in ids)
            {
               ExcluiNotificacao(id);
            }

            var viewModel = new ConsultaNotificacaoViewModel { TipoPublicacao = retornaETipoPublicacaoAplicacao() };
            viewModel = caixaEntradaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            EmiteMensagem(true);

            return PartialView("~/Views/Administracao/Notificacao/_GridNotificacaoEntrada.cshtml", viewModel);
        }

        public PartialViewResult MarcarLidaNotificacoes(List<int> ids)
        {
            if (!UsuarioEstaLogado) return null;

            foreach (var id in ids)
            {
                AtualizarNotificacaoLida(id);
            }

            var viewModel = new ConsultaNotificacaoViewModel { TipoPublicacao = retornaETipoPublicacaoAplicacao() };
            viewModel = caixaEntradaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            EmiteMensagem(true);

            return PartialView("~/Views/Administracao/Notificacao/_GridNotificacaoEntrada.cshtml", viewModel);
        }

        private void ExcluiNotificacao(int id)
        {
            var notificacaoLidaBusiness = new NotificacaoLidaBusiness {UsuarioLogado = UsuarioLogado};
            notificacaoLidaBusiness.InativarNotificacaoLida(id);
            AdicionarMensagens(notificacaoLidaBusiness.ObterMensagens());
        }

       
    }
}