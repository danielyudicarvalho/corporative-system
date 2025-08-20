namespace MVC.Controllers.Art.TOS
{
    using Application.Interfaces.Modules.Art.Tos;
    using Application.Interfaces.Modules.Art.Tos.DePara;
    using Application.ViewModel.Art.TOS;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Administracao;
    using Business.Logic.Art;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Art.Tos;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class TipoObraServicoArtController : BaseController
    {
        private const string controller = "TipoObraServicoArt";
        private readonly TipoObraServicoArtBusiness _business;
        private readonly GrupoArtBusiness _grupoArtBusiness;
        private readonly AreaBusiness _areaBusiness;
        private readonly IConsultaDeParaTOSApplication _consultaDeParaTOSApp;
        private readonly ITipoObraServicoArtApplication _tipoObraServicoArtApp;
        private readonly IDeParaTipoObraServicoArtApplication _deParaTipoObraServicoArtApp;
        private readonly IGrupoArtApplication _grupoArtApp;

        public TipoObraServicoArtController(IConsultaDeParaTOSApplication consultaDeParaTOSApp, ITipoObraServicoArtApplication tipoObraServicoArtApp,
            IDeParaTipoObraServicoArtApplication deParaTipoObraServicoArtApp, IGrupoArtApplication grupoArtApp)
        {
            _business = new TipoObraServicoArtBusiness();
            _areaBusiness = new AreaBusiness();
            _grupoArtBusiness = new GrupoArtBusiness();
            _consultaDeParaTOSApp = consultaDeParaTOSApp;
            _tipoObraServicoArtApp = tipoObraServicoArtApp;
            _deParaTipoObraServicoArtApp = deParaTipoObraServicoArtApp;
            _grupoArtApp = grupoArtApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaTipoObraServicoArtViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) };
            return View("~/Views/Art/TOS/TipoObraServico/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller), HttpGet]
        public ActionResult Filtrar(PesquisaTipoObraServicoArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.Entidade = Mapper.Map<TipoObraServicoArt>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Art/TOS/TipoObraServico/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new TipoObraServicoArtViewModel();
            viewModel = ConfigurarViewModel(viewModel);
            return View("~/Views/Art/TOS/TipoObraServico/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller), HttpPost]
        public ActionResult Inserir(TipoObraServicoArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            _business.UsuarioLogado = UsuarioLogado;
            _business.Entidade = Mapper.Map<TipoObraServicoArt>(viewModel);
            _business.Inserir();
            EmiteMensagem(_business.ObterMensagens());

            if (_business.EhValido) return RedirectToAction("Index");

            viewModel = ConfigurarViewModel(viewModel);
            return View("~/Views/Art/TOS/TipoObraServico/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            var viewModel = Mapper.Map<TipoObraServicoArtViewModel>(_business.ObterPorID(id));
            if (viewModel == null) return RedirectToAction("Index");

            viewModel = ConfigurarViewModel(viewModel);
            return View("~/Views/Art/TOS/TipoObraServico/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(TipoObraServicoArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            _business.UsuarioLogado = UsuarioLogado;
            _business.Entidade = Mapper.Map<TipoObraServicoArt>(viewModel);
            _business.Editar();
            EmiteMensagem(_business.ObterMensagens());

            if (_business.EhValido) return RedirectToAction("Index");

            viewModel = ConfigurarViewModel(viewModel);
            return View("~/Views/Art/TOS/TipoObraServico/Inserir.cshtml", viewModel);
        }

        public ActionResult Cancelar(PesquisaTipoObraServicoArtViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.Cancelar(id);
            EmiteMensagem(_business.ObterMensagens(), true);
            _business.Entidade = Mapper.Map<TipoObraServicoArt>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Art/TOS/TipoObraServico/_Filtrar.cshtml", viewModel);
        }

        public ActionResult Ativar(PesquisaTipoObraServicoArtViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.Ativar(id);
            EmiteMensagem(_business.ObterMensagens(), true);
            _business.Entidade = Mapper.Map<TipoObraServicoArt>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Art/TOS/TipoObraServico/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult ObtemTipoObraServicoArtPorGrupo(int grupoID)
        {
            var retorno = new TipoObraServicoArtBusiness().ObterTodosTiposObraServico(grupoID).AsEnumerable().Select(n => new Select2
            {
                text = n.Descricao,
                id = n.TipoObraServicoArtID.ToString()
            });
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterSubGrupo(int grupoArtID)
        {
            var retorno = ObterSubGrupos(grupoArtID).Select(n => new Select2
            {
                text = n.Text,
                id = n.Value
            });
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        private void Pesquisar(ref PesquisaTipoObraServicoArtViewModel viewModel)
        {
            _business.PaginaAtual = viewModel.PaginaAtual;
            _business.ConsultarPaginacao();
            viewModel.QtdItens = _business.QtdtItens;
            viewModel.QtdPaginas = _business.QtdPaginas;
            viewModel.TiposObraServicoArts = _business.TiposObraServicoArts;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
        private IEnumerable<SelectListItem> ObterGrupos()
        {
            return _grupoArtBusiness.ObterTodosGrupos().Select(a => new SelectListItem { Text = a.Descricao, Value = a.GrupoArtID.ToString() });
        }
        private IEnumerable<SelectListItem> ObterSubGrupos(int grupoArtID)
        {
            return _grupoArtBusiness.ObterSubGrupos(grupoArtID).Select(a => new SelectListItem { Text = a.Descricao, Value = a.GrupoArtID.ToString() });
        }
        private TipoObraServicoArtViewModel ConfigurarViewModel(TipoObraServicoArtViewModel viewModel)
        {
            viewModel.Camaras = _areaBusiness.ObterCamarasAtivas();
            viewModel.Grupos = ObterGrupos();

            if (viewModel.GrupoArtID.HasValue)
            {
                var grupoArt = _grupoArtBusiness.ObterPorID(viewModel.GrupoArtID.Value);
                if (grupoArt != null)
                {
                    viewModel.GrupoAuxArtID = grupoArt.GrupoArtPaiID;
                    viewModel.SubGruposArt = ObterSubGrupos(viewModel.GrupoAuxArtID ?? 0);
                }
            }

            if (viewModel.TipoObraServicoArtPaiID.HasValue)
            {
                var tiposObraServico = _business.ObterPorID(viewModel.TipoObraServicoArtPaiID.Value);
                if (tiposObraServico != null) viewModel.Tipos = new List<SelectListItem> { new SelectListItem { Text = tiposObraServico.Descricao, Value = tiposObraServico.TipoObraServicoArtID.ToString() } };
            }

            return viewModel;
        }
    }
}