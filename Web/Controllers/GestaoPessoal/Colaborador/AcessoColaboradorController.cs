namespace MVC.Controllers.GestaoPessoal.Colaborador
{
    using Application.ViewModel.GestaoPessoal.Colaborador;
    using MVC.Architecture;    
    using System.Web.Mvc;
    public partial class ColaboradorController
    {        
        [PermissaoAcesso("ConcederAcesso", _controller)]
        public PartialViewResult CarregarModalAcesso(int id)
        {
            if (!UsuarioEstaLogado) return null;                     

            return PartialView("~/Views/GestaoPessoal/Colaborador/Visualizar/Acesso/_ConcederAcessoModal.cshtml", new AcessoColaboradorViewModel { ColaboradorID = id});
        }

        [HttpPost]
        [PermissaoAcesso("ConcederAcesso", _controller)]
        public ActionResult ConcederAcesso(AcessoColaboradorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            viewModel = _colaboradorApp.ConcederAcesso(viewModel, UsuarioLogado);

            if (!viewModel.EhValido)
                return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/GestaoPessoal/Colaborador/Visualizar/Acesso/_Acessos.cshtml", ObterParaVisualizar(viewModel.ColaboradorID));

        }        
    

        [PermissaoAcesso("CancelarAcesso", _controller)]
        public ActionResult CancelarAcesso(int id, int colaboradorAcessoForaExpedienteID)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            var viewModel = _colaboradorApp.CancelarAcesso(id, colaboradorAcessoForaExpedienteID, UsuarioLogado);

            if (!viewModel.EhValido)
                return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/GestaoPessoal/Colaborador/Visualizar/Acesso/_Acessos.cshtml", ObterParaVisualizar(id));

        }

    }
}