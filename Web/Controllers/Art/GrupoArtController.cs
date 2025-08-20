using Domain.Logic.Entities.Art.Tos;

namespace MVC.Controllers.Art
{
    using Application.ViewModel.Art.TOS;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Administracao;
    using Business.Logic.Art;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class GrupoArtController : BaseController
    {
        private const string controller = "GrupoArt";
        private readonly GrupoArtBusiness _business;
        private readonly AreaBusiness _areaBusiness;

        public GrupoArtController()
        {
            _business = new GrupoArtBusiness();
            _areaBusiness = new AreaBusiness();
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaGrupoArtViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) };
            return View("~/Views/Art/TOS/Grupo/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller), HttpGet]
        public ActionResult Filtrar(PesquisaGrupoArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.Entidade = Mapper.Map<GrupoArt>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Art/TOS/Grupo/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new GrupoArtViewModel();
            viewModel = ConfigurarViewModel(viewModel);
            return View("~/Views/Art/TOS/Grupo/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller), HttpPost]
        public ActionResult Inserir(GrupoArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            _business.UsuarioLogado = UsuarioLogado;
            _business.Entidade = Mapper.Map<GrupoArt>(viewModel);
            _business.Inserir();
            EmiteMensagem(_business.ObterMensagens());

            if (_business.EhValido) return RedirectToAction("Index");

            viewModel = ConfigurarViewModel(viewModel);
            return View("~/Views/Art/TOS/Grupo/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            _business.Obter(id);
            var viewModel = Mapper.Map<GrupoArtViewModel>(_business.Entidade);

            viewModel = ConfigurarViewModel(viewModel);
            return View("~/Views/Art/TOS/Grupo/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(GrupoArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            _business.UsuarioLogado = UsuarioLogado;
            _business.Entidade = Mapper.Map<GrupoArt>(viewModel);
            _business.Editar();
            EmiteMensagem(_business.ObterMensagens());

            if (_business.EhValido) return RedirectToAction("Index");

            viewModel = ConfigurarViewModel(viewModel);
            return View("~/Views/Art/TOS/Grupo/Inserir.cshtml", viewModel);
        }

        public ActionResult Cancelar(PesquisaGrupoArtViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.Cancelar(id);
            EmiteMensagem(_business.ObterMensagens(), true);
            _business.Entidade = Mapper.Map<GrupoArt>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Art/TOS/Grupo/_Filtrar.cshtml", viewModel);
        }

        public ActionResult Ativar(PesquisaGrupoArtViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.Ativar(id);
            EmiteMensagem(_business.ObterMensagens(), true);
            _business.Entidade = Mapper.Map<GrupoArt>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Art/TOS/Grupo/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult ObterGrupo(string descricao)
        {
            var gru = _business.ObtemGrupoArtPorDescricao(descricao).ToList();
            var grupos = gru.Select(x => new { id = x.GrupoArtID, text = x.Descricao });
            return Json(grupos, JsonRequestBehavior.AllowGet);
        }

        private GrupoArtViewModel ConfigurarViewModel(GrupoArtViewModel viewModel)
        {
            viewModel.Camaras = _areaBusiness.ObterCamarasAtivas();

            if (!viewModel.GrupoArtPaiID.HasValue) return viewModel;

            var grupoaArt = _business.ObterPorID(viewModel.GrupoArtPaiID.Value);
            if (grupoaArt != null)
                viewModel.GruposArt = new List<SelectListItem> { new SelectListItem { Text = grupoaArt.Descricao, Value = grupoaArt.GrupoArtID.ToString() } };

            return viewModel;
        }
        private void Pesquisar(ref PesquisaGrupoArtViewModel viewModel)
        {
            _business.PaginaAtual = viewModel.PaginaAtual;
            _business.ConsultarPaginacao();
            viewModel.QtdItens = _business.QtdtItens;
            viewModel.QtdPaginas = _business.QtdPaginas;
            viewModel.Grupos = _business.GruposArt;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}