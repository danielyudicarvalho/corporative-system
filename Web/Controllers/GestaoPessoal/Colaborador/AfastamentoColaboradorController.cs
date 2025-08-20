namespace MVC.Controllers.GestaoPessoal.Colaborador
{
    using Application.ViewModel.GestaoPessoal.Colaborador;
    using Architecture;
    using System.Web.Mvc;
    public partial class ColaboradorController
    {        
        [PermissaoAcesso("InserirAfastamento", _controller)]
        public PartialViewResult CarregarModalfastamento(int id)
        {
            if (!UsuarioEstaLogado) return null;

            var viewModel = new AfastamentoColaboradorViewModel
            {
                ColaboradorID = id,
                Tipos = tipoAfastamentoApp.ObterAtivos()
            };            

            return PartialView("~/Views/GestaoPessoal/Colaborador/Visualizar/Afastamento/_AfastamentoModal.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("InserirAfastamento", _controller)]
        public ActionResult InserirAfastamento(AfastamentoColaboradorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            viewModel = _colaboradorApp.InserirAfastamento(viewModel, UsuarioLogado);

            if (!viewModel.EhValido)
                return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/GestaoPessoal/Colaborador/Visualizar/Afastamento/_Afastamentos.cshtml", ObterParaVisualizar(viewModel.ColaboradorID));

        }

        
        [PermissaoAcesso("FinalizarAfastamento", _controller)]
        public ActionResult FinalizarAfastamento(int id,int afastamentoID)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

           var viewModel = _colaboradorApp.FinalizarAfastamento(id,afastamentoID, UsuarioLogado);

            if (!viewModel.EhValido)
                return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/GestaoPessoal/Colaborador/Visualizar/Afastamento/_Afastamentos.cshtml", ObterParaVisualizar(viewModel.ColaboradorID));

        }

        [PermissaoAcesso("CancelarAfastamento", _controller)]
        public ActionResult CancelarAfastamento(int id, int afastamentoID)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            var viewModel = _colaboradorApp.CancelarAfastamento(id, afastamentoID, UsuarioLogado);

            if (!viewModel.EhValido)
                return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/GestaoPessoal/Colaborador/Visualizar/Afastamento/_Afastamentos.cshtml", ObterParaVisualizar(viewModel.ColaboradorID));

        }

    }
}