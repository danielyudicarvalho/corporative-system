namespace MVC.Controllers.GestaoPessoal.Colaborador
{
    using Application.ViewModel.GestaoPessoal.Colaborador;
    using Architecture;
    using System.Web.Mvc;
    public partial class ColaboradorController
    {
        [PermissaoAcesso("InserirLotacao", _controller)]
        public PartialViewResult InserirLotacao(int id)
        {
            if (!UsuarioEstaLogado) return null;

            var viewModel = new LotacaoColaboradorViewModel
            {
                ColaboradorID = id
            };

            ConfigurarCargoAreaViwModel(ref viewModel);

            return PartialView("~/Views/GestaoPessoal/Colaborador/Visualizar/Lotacao/_PessoaAreaModal.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("EditarLotacao", _controller)]
        public ActionResult AssociarLotacao(LotacaoColaboradorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            viewModel = _colaboradorApp.AtualizarInserirLotacao(viewModel, UsuarioLogado);

            if (!viewModel.EhValido)
                return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/GestaoPessoal/Colaborador/Visualizar/Lotacao/_Lotacoes.cshtml", ObterParaVisualizar(viewModel.ColaboradorID));

        }

        [PermissaoAcesso("EditarLotacao", _controller)]
        public ActionResult EditarLotacao(int id, int pessoAreaID)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            var viewModel = _colaboradorApp.ObterParaParaEditarLotacao(id,pessoAreaID);

            if(!viewModel.EhValido)
                EmiteMensagem(viewModel.ObterMensagens());

            viewModel.ColaboradorID = id;
            ConfigurarCargoAreaViwModel(ref viewModel);

            return PartialView("~/Views/GestaoPessoal/Colaborador/Visualizar/Lotacao/_PessoaAreaModal.cshtml", viewModel);
        }


        [HttpPost]
        [PermissaoAcesso("FinalizarLotacao", _controller)]
        public ActionResult FinalizarLotacao(LotacaoColaboradorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            viewModel = _colaboradorApp.FinalizarLotacao(viewModel, UsuarioLogado);

            if (!viewModel.EhValido)
                return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/GestaoPessoal/Colaborador/Visualizar/Lotacao/_Lotacoes.cshtml", ObterParaVisualizar(viewModel.ColaboradorID));

        }


        private void ConfigurarCargoAreaViwModel(ref LotacaoColaboradorViewModel viewModel)
        {
            viewModel.Areas = _areaApp.ObterAreasAtivasSelectList();
            viewModel.Cargos = _cargoApp.ObterCargosAtivosSelectList();
        }

    }
}