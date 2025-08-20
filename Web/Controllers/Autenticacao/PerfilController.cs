namespace MVC.Controllers.Autenticacao
{
    using Application.Interfaces.Modules.Autenticacao.Perfil;
    using Application.ViewModel.Autenticacao.Perfil;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class PerfilController : BaseController
    {
        private readonly PerfilBusiness business;
        private readonly IPerfilApplication app;
        private readonly IConsultaPerfilApplication consultaApp;

        public PerfilController(IPerfilApplication app, IConsultaPerfilApplication consultaApp)
        {
            this.app = app;
            this.consultaApp = consultaApp;
            business = new PerfilBusiness();
        }       

        [HttpGet, PermissaoAcesso("Index", "Perfil")]
        public ActionResult Index()
        {
            return View("~/Views/Autenticacao/Perfil/Index.cshtml", new PesquisarPerfilViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina("Perfil") });
        }

        [PermissaoAcesso("Index", "Perfil")]
        public ActionResult PesquisarPerfilMnt(PesquisarPerfilViewModel viewModel)
        {
            Pesquisar(viewModel);
            return PartialView("~/Views/Autenticacao/Perfil/_ResultadoPesquisaPerfilMnt.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", "Perfil")]
        public ActionResult Inserir()
        {
            return View("~/Views/Autenticacao/Perfil/Inserir.cshtml", new PerfilViewModel());
        }

        [HttpPost, PermissaoAcesso("Inserir", "Perfil")]
        public ActionResult Inserir(PerfilViewModel viewModel)
        {
            if (ModelState.IsValid && UsuarioEstaLogado)
            {
                viewModel = app.Inserir(viewModel, UsuarioLogado);

                EmiteMensagem(viewModel.ObterMensagens());
                if (viewModel.EhValido)
                    return RedirectToAction("Index");
            }

            return View("~/Views/Autenticacao/Perfil/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", "Perfil")]
        public ActionResult Editar(int id)
        {
            var viewModel = app.ObterPorID(id);
            if (!viewModel.EhValido)
                EmiteMensagem(viewModel.ObterMensagens());

            return View("~/Views/Autenticacao/Perfil/Editar.cshtml", viewModel);
        }
       

        [HttpPost, PermissaoAcesso("Editar", "Perfil")]
        public ActionResult Editar(PerfilViewModel viewModel)
        {
            if (ModelState.IsValid && UsuarioEstaLogado)
            {
                
                viewModel = app.Editar(viewModel, UsuarioLogado);
                EmiteMensagem(viewModel.ObterMensagens());
                if (viewModel.EhValido)
                    return RedirectToAction("Index");
            }

            return View("~/Views/Autenticacao/Perfil/Editar.cshtml", viewModel);
        }


        [PermissaoAcesso("Cancelar", "Perfil")]
        public ActionResult Cancelar(int id, PesquisarPerfilViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewCancelar = app.Cancelar(id, UsuarioLogado);
            EmiteMensagem(viewCancelar.ObterMensagens());
            Pesquisar(viewModel);
            return PartialView("~/Views/Autenticacao/Perfil/_ResultadoPesquisaPerfilMnt.cshtml", viewModel);
        }


        [PermissaoAcesso("PerfilMetodo", "Perfil")]
        public ActionResult PerfilMetodo(int id)
        {            
            var viewModel = Mapper.Map<AssociarPerfilMetodoViewModel>(app.ObterParaAssociarMetodos(id));
            viewModel.MetodosAtivos = new MetodoBusiness().ObterTodosAtivos().ToList();
            return View("~/Views/Autenticacao/Perfil/PerfilMetodo.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("PerfilMetodo", "Perfil")]
        public ActionResult PerfilMetodo(AssociarPerfilMetodoViewModel viewModel)
        {
            business.SalvarPerfilMetodo(UsuarioLogado, viewModel.PerfilID, viewModel.ModulosAcessoRapidoPermitidos, Mapper.Map<List<PerfilMetodo>>(viewModel.MetodosPermitidos.Where(x => x.Permitir)));
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido) return RedirectToAction("Index");
            
            viewModel = Mapper.Map<AssociarPerfilMetodoViewModel>(app.ObterParaAssociarMetodos(viewModel.PerfilID));
            viewModel.MetodosAtivos = new MetodoBusiness().ObterTodosAtivos().ToList();
            return View("~/Views/Autenticacao/Perfil/PerfilMetodo.cshtml", viewModel);
        }

        private void Pesquisar(PesquisarPerfilViewModel viewModel)
        {
            viewModel = consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina("Perfil");
        }
    }
}