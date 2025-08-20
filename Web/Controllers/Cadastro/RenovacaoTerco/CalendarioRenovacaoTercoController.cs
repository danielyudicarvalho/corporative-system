namespace MVC.Controllers.Cadastro.RenovacaoTerco
{
    using Application.Interfaces.Modules.Cadastro.RenovacaoTerco;
    using Application.ViewModel.Cadastro.RenovacaoTerco;
    using Application.ViewModel.Cadastro.RenovacaoTerco.Calendario;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro.RenovacaoTerco;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.Web.Mvc;

    public partial class CalendarioRenovacaoTercoController : BaseController
    {
        private const string _controller = "CalendarioRenovacaoTerco";
        private readonly CalendarioRenovacaoTercoBusiness _business;
        private readonly IProfissionalTituloRenovacaoTercoApplication _profissionalTituloRenovacaoTercoApp;

        public CalendarioRenovacaoTercoController(IProfissionalTituloRenovacaoTercoApplication profissionalTituloRenovacaoTercoApp)
        {
            _profissionalTituloRenovacaoTercoApp = profissionalTituloRenovacaoTercoApp;
            _business = new CalendarioRenovacaoTercoBusiness();
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/RenovacaoTerco/Calendario/Inserir.cshtml", new CalendarioRenovacaoTercoViewModel());
        }

        [PermissaoAcesso("Inserir", _controller), HttpPost]
        public ActionResult Inserir(CalendarioRenovacaoTercoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            _business.UsuarioLogado = UsuarioLogado;
            _business.Entidade = Mapper.Map<CalendarioRenovacaoTerco>(viewModel);
            _business.Inserir();
            EmiteMensagem(_business.ObterMensagens());

            if (_business.EhValido) return RedirectToAction("Index");

            return View("~/Views/Cadastro/RenovacaoTerco/Calendario/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Carga", _controller)]
        public ActionResult Carga()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/RenovacaoTerco/Calendario/Carga.cshtml", new CargaProfissionalTituloRenovacaoTercoViewModel());
        }

        [PermissaoAcesso("Carga", _controller), HttpPost]
        public ActionResult Carga(CargaProfissionalTituloRenovacaoTercoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _profissionalTituloRenovacaoTercoApp.Inserir(viewModel, UsuarioLogado);
            EmiteMensagem(_profissionalTituloRenovacaoTercoApp.Entidade.ObterMensagens());

            if (_profissionalTituloRenovacaoTercoApp.Entidade.EhValido) return RedirectToAction("Index");

            return View("~/Views/Cadastro/RenovacaoTerco/Calendario/Carga.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", _controller)]
        public ActionResult Editar(int id)
        {
            return View("~/Views/Cadastro/RenovacaoTerco/Calendario/Inserir.cshtml", Mapper.Map<CalendarioRenovacaoTercoViewModel>(_business.Obter(id)));
        }

        [PermissaoAcesso("Editar", _controller), HttpPost]
        public ActionResult Editar(CalendarioRenovacaoTercoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            _business.UsuarioLogado = UsuarioLogado;
            _business.Entidade = Mapper.Map<CalendarioRenovacaoTerco>(viewModel);
            _business.Editar();
            EmiteMensagem(_business.ObterMensagens());

            if (_business.EhValido) return RedirectToAction("Index");

            return View("~/Views/Cadastro/RenovacaoTerco/Calendario/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", _controller)]
        public ActionResult Cancelar(int id, PesquisaCalendarioRenovacaoTercoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.Cancelar(id);
            EmiteMensagem(_business.ObterMensagens(), true);
            _business.Entidade = Mapper.Map<CalendarioRenovacaoTerco>(viewModel);
            return PartialView("~/Views/Cadastro/RenovacaoTerco/Calendario/Manutencao/_ResultadoPaginacao.cshtml", Pesquisar(viewModel));
        }

        [PermissaoAcesso("Visualizar", _controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var calendario = _business.Obter(id);
            if (calendario == null)
            {
                AdicionarMensagem(new Mensagem("Calendário não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                EmiteMensagem();
                return RedirectToAction("Index");
            }

            var viewModel = Mapper.Map<VisualizarCalendarioRenovacaoTercoViewModel>(calendario);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return View("~/Views/Cadastro/RenovacaoTerco/Calendario/Visualizar.cshtml", viewModel);
        }
    }
}