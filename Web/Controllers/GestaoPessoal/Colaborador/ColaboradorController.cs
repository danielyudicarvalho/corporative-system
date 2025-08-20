namespace MVC.Controllers.GestaoPessoal.Colaborador
{
    using Application.ViewModel.GestaoPessoal.Colaborador.Visualizar;
    using Application.Interfaces.Modules.Administracao;
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Application.Interfaces.Modules.GestaoPessoal.Colaborador;
    using Architecture;
    using System.Web.Mvc;

    public partial class ColaboradorController : BaseController
    {
        private const string _controller = "Colaborador";
        private readonly IConsultaColaboradorApplication _consultaColaboradorApp;
        private readonly IColaboradorApplication _colaboradorApp;
        private readonly IAreaApplication _areaApp;
        private readonly ICargoApplication _cargoApp;
        private readonly IPessoaFisicaApplication _pessoaFisicaApp;
        private readonly ITipoAfastamentoColaboradorApplication tipoAfastamentoApp;

        public ColaboradorController(IConsultaColaboradorApplication consultaColaboradorApp, IColaboradorApplication colaboradorApp, IAreaApplication areaApp, ICargoApplication cargoApp,
            IPessoaFisicaApplication pessoaFisicaApp, ITipoAfastamentoColaboradorApplication tipoAfastamentoApp)
        {
            _consultaColaboradorApp = consultaColaboradorApp;
            _colaboradorApp = colaboradorApp;
            _areaApp = areaApp;
            _cargoApp = cargoApp;
            _pessoaFisicaApp = pessoaFisicaApp;
            this.tipoAfastamentoApp = tipoAfastamentoApp;
        }

        [PermissaoAcesso("Ativar", _controller)]
        public ActionResult Ativar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _colaboradorApp.Ativar(id, UsuarioLogado);
            EmiteMensagem(_colaboradorApp.Entidade.ObterMensagens());

            return RedirectToAction("Visualizar", new {id});

        }

        [PermissaoAcesso("Inativar", _controller)]
        public ActionResult Inativar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _colaboradorApp.Inativar(id, UsuarioLogado);
            EmiteMensagem(_colaboradorApp.Entidade.ObterMensagens());

            return RedirectToAction("Visualizar", new {id });
        }


        [PermissaoAcesso("Visualizar", _controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = ObterParaVisualizar(id);

            if (viewModel == null) return RedirectToAction("Index");

            
            return View("~/Views/GestaoPessoal/Colaborador/Visualizar/Visualizar.cshtml", viewModel);
        }

        private VisualizarColaboradorViewModel ObterParaVisualizar(int id)
        {
            var viewModel = _colaboradorApp.ObterParaVisualizar(id);

            if (viewModel != null)
                viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);

            return viewModel;
        }

    }
}