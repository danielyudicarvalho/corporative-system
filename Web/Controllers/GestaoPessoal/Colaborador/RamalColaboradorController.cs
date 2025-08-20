namespace MVC.Controllers.GestaoPessoal.Colaborador
{
    using Application.ViewModel.GestaoPessoal.Colaborador;
    using Architecture;
    using System.Web.Mvc;
    public partial class ColaboradorController
    {

        [HttpPost]
        [PermissaoAcesso("InserirRamal", _controller)]
        public ActionResult InserirRamal(RamalColaboradorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            viewModel = _colaboradorApp.InserirRamal(viewModel, UsuarioLogado);

            if (!viewModel.EhValido)
                return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/GestaoPessoal/Colaborador/Visualizar/Lotacao/_Lotacoes.cshtml", ObterParaVisualizar(viewModel.ColaboradorID));

        }

        [HttpPost]
        [PermissaoAcesso("CancelarRamal", _controller)]
        public ActionResult CancelarRamal(RamalColaboradorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            viewModel = _colaboradorApp.CancelarRamal(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/GestaoPessoal/Colaborador/Visualizar/Lotacao/_Lotacoes.cshtml", ObterParaVisualizar(viewModel.ColaboradorID));

        }


    }
}