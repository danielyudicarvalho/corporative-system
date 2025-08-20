namespace MVC.Controllers.Administracao.Servico
{
    using System.Web.Mvc;
    using Application.ViewModel.Administracao.Servico;
    using Architecture;
    public partial class ServicoController 
    {
        [HttpGet]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Aprovador(int id)
        {
            var viewModel = servicoApp.ObterParaInformarAprovadorPorID(id);
            viewModel.Areas = areaApp.ObterAreasAtivasSelectList();
            viewModel.Cargos = cargoApp.ObterCargosAtivosSelectList();

            return View("~/Views/Administracao/Servico/Aprovador/Aprovador.cshtml", viewModel);
        }


        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Aprovador(InserirServicoAprovadorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            viewModel = servicoApp.InserirAprovador(viewModel,UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(),true);

            return PartialView("~/Views/Administracao/Servico/Aprovador/_Aprovadores.cshtml", ConfigurarViewModeInserirAprovador(servicoApp.ObterParaInformarAprovadorPorID(viewModel.ServicoID)));
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CancelarAprovador(int id, int servicoAprovadorID)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            var viewModel = servicoApp.CancelarAprovador(id,servicoAprovadorID, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Administracao/Servico/Aprovador/_Aprovadores.cshtml", viewModel);
        }

        private InserirServicoAprovadorViewModel ConfigurarViewModeInserirAprovador(InserirServicoAprovadorViewModel viewModel)
        {
            if (viewModel == null) return null;

            foreach (var aprovador in viewModel.Aprovadores)
            {
                if (string.IsNullOrEmpty(aprovador.Cargo))
                    aprovador.Cargo = cargoApp.ObterCargoPorID(aprovador.CargoID)?.Nome;

                if (string.IsNullOrEmpty(aprovador.Area))
                    aprovador.Area = areaApp.ObterAreaPorID(aprovador.AreaID)?.DescricaoComSigla;
            }

            return viewModel;
        }

    }
}