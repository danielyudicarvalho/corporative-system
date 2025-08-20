using Business.Logic.Autenticacao;
using MVC.Architecture;
using System.Web.Mvc;
using Application.ViewModel.Autenticacao.GrupoAcesso;
using AutoMapper;
using Domain.Logic.Entities.Autenticacao;
using Application.Interfaces.Modules.Autenticacao.Perfil;

namespace MVC.Controllers.Autenticacao
{
    public class GrupoAcessoController : BaseController
    {
        private readonly GrupoAcessoBusiness business;
        private readonly IPerfilApplication perfilApp;

        private const string controller = "GrupoAcesso";

        public GrupoAcessoController(IPerfilApplication perfilApp)
        {
            business = new GrupoAcessoBusiness();
            this.perfilApp = perfilApp;
        }

        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            return View("~/Views/Autenticacao/GrupoAcesso/Index.cshtml", new PesquisarGrupoAcessoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult PesquisarGrupoAcessoMnt(PesquisarGrupoAcessoViewModel viewModel)
        {
            business.Entidade = Mapper.Map<GrupoAcesso>(viewModel);
            business.PaginaAtual = viewModel.PaginaAtual;
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.GruposAcessos = business.GruposAcessos;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Autenticacao/GrupoAcesso/_ResultadoPesquisaMnt.cshtml", viewModel);
        }


        [PermissaoAcesso("AssociarPerfil", controller)]
        public ActionResult AssociarPerfil(int id)
        {
            var grupoAcesso = business.Obter(id);
            var viewModel = Mapper.Map<GrupoAcessoAssociarPerfilViewModel>(grupoAcesso);
            viewModel.Perfis = perfilApp.ObterTodosAtivos();
            return View("~/Views/Autenticacao/GrupoAcesso/Associar.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("AssociarPerfil", controller)]
        public ActionResult AssociarPerfil(GrupoAcessoAssociarPerfilViewModel viewModel)
        {
            business.Entidade = Mapper.Map<GrupoAcesso>(viewModel);
            business.UsuarioLogado = UsuarioLogado;
            business.AssociarPerfil(viewModel.PerfisPermitidos);
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido)
                return RedirectToAction("Index");

            var grupoAcesso = business.Obter(viewModel.GrupoAcessoID);
            viewModel = Mapper.Map<GrupoAcessoAssociarPerfilViewModel>(grupoAcesso);
            viewModel.Perfis = perfilApp.ObterTodosAtivos();

            return View("~/Views/Autenticacao/GrupoAcesso/Associar.cshtml", viewModel);
        }
    }
}