namespace MVC.Controllers.Reuniao.Pauta
{
    using Application.Interfaces.Modules.Reuniao.Pauta;
    using Application.ViewModel.Reuniao.Pauta.Configurador;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using System.Web.Mvc;

    public class ReuniaoConfiguradorPautaController : BaseController
    {
        private const string _controller = "ReuniaoConfiguradorPauta";
        private readonly IReuniaoConfiguradorPautaApplication _configuradorPautaApp;

        public ReuniaoConfiguradorPautaController(IReuniaoConfiguradorPautaApplication configuradorPautaApp)
        {
            _configuradorPautaApp = configuradorPautaApp;
        }

        [PermissaoAcesso("Index", _controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Reuniao/Configurador/Index.cshtml", ObtemLinkPermitidoNaPagina(_controller));
        }

        [PermissaoAcesso("Visualizar", _controller)]
        public ActionResult Visualizar(EFinalidadeReuniao finalidadeValorID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _configuradorPautaApp.ObterParaVisualizar(finalidadeValorID);

            if (viewModel.EhValido)
            {
                viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
                return View("~/Views/Reuniao/Configurador/Visualizar/Visualizar.cshtml", viewModel);
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CarregarModalInserir(EFinalidadeReuniao finalidadeValorID, int? reuniaoConfiguradorPautaPaiID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var sequencia = _configuradorPautaApp.ObterMaiorSequenciaPorFinalidade(finalidadeValorID, reuniaoConfiguradorPautaPaiID);
            return PartialView("~/Views/Reuniao/Configurador/Visualizar/_FormModalInserirOuEditar.cshtml", new InserirOuEditarReuniaoConfiguradorPautaViewModel
            {
                FinalidadeValorID = finalidadeValorID,
                ReuniaoConfiguradorPautaPaiID = reuniaoConfiguradorPautaPaiID,
                TituloModal = $"Inserir Configurador{(!reuniaoConfiguradorPautaPaiID.HasValue ? string.Empty : " Filho")}",
                Sequencia = sequencia.HasValue ? sequencia + 1 : 1
            });
        }

        [PermissaoAcesso("Editar", _controller)]
        public ActionResult CarregarModalEditar(int reuniaoConfiguradorPautaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _configuradorPautaApp.ObterParaEditar(reuniaoConfiguradorPautaID);
            EmiteMensagem(viewModel.ObterMensagens());
            viewModel.TituloModal = $"Editar Configurador{(!viewModel.ReuniaoConfiguradorPautaPaiID.HasValue ? string.Empty : " Filho")}";
            return PartialView("~/Views/Reuniao/Configurador/Visualizar/_FormModalInserirOuEditar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult Inserir(InserirOuEditarReuniaoConfiguradorPautaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizar = _configuradorPautaApp.Inserir(viewModel, UsuarioLogado);
            if (!viewModelVisualizar.EhValido) return AlertErro(viewModelVisualizar.ObterMensagens());

            EmiteMensagem(viewModelVisualizar.ObterMensagens());
            viewModelVisualizar.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return PartialView($"~/Views/Reuniao/Configurador/Visualizar/_Configuradores.cshtml", viewModelVisualizar);
        }

        [HttpPost, PermissaoAcesso("Editar", _controller)]
        public ActionResult Editar(InserirOuEditarReuniaoConfiguradorPautaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizar = _configuradorPautaApp.Editar(viewModel, UsuarioLogado);
            if (!viewModelVisualizar.EhValido) return AlertErro(viewModelVisualizar.ObterMensagens());

            EmiteMensagem(viewModelVisualizar.ObterMensagens());
            viewModelVisualizar.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return PartialView($"~/Views/Reuniao/Configurador/Visualizar/_Configuradores.cshtml", viewModelVisualizar);
        }

        [HttpPost, PermissaoAcesso("Cancelar", _controller)]
        public ActionResult Cancelar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _configuradorPautaApp.Cancelar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);

            return PartialView($"~/Views/Reuniao/Configurador/Visualizar/_Configuradores.cshtml", viewModel);
        }
    }
}