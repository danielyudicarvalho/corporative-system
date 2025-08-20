using MVC.Architecture;
using System.Web.Mvc;
using Application.ViewModel.Autenticacao.Modulo;
using AutoMapper;
using Business.Logic.Autenticacao;
using Domain.Logic.Entities.Autenticacao;

namespace MVC.Controllers.Autenticacao
{
    [Authorize]
    public class ModuloController : BaseController
    {
        private const string controller = "Modulo";
        private readonly ModuloBusiness business;

        public ModuloController()
        {
            business = new ModuloBusiness();
        }

        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            return View("~/Views/Autenticacao/Modulo/Index.cshtml",
                new PesquisaModuloViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult PesquisarModuloMnt(PesquisaModuloViewModel viewModel)
        {
            business.Entidade = Mapper.Map<Modulo>(viewModel);
            business.PaginaAtual = viewModel.PaginaAtual;
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Modulos = business.Modulos;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Autenticacao/Modulo/_ResultadoPesquisaModuloMnt.cshtml", viewModel);
        }

        [HttpGet]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            return View("~/Views/Autenticacao/Modulo/Inserir.cshtml", new ModuloViewModel());
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(ModuloViewModel viewModel)
        {
            business.Entidade = Mapper.Map<Modulo>(viewModel);
            business.Inserir();
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido)
                return RedirectToAction("Index");

            return View("~/Views/Autenticacao/Modulo/Inserir.cshtml", viewModel);
        }


        [HttpGet]
        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            business.Obter(id);
            var viewModel = Mapper.Map<ModuloViewModel>(business.Entidade);

            return View("~/Views/Autenticacao/Modulo/Inserir.cshtml",viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(ModuloViewModel viewModel)
        {
            business.Entidade = Mapper.Map<Modulo>(viewModel);
            business.Editar();
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido)
                return RedirectToAction("Index");

            return View("~/Views/Autenticacao/Modulo/Inserir.cshtml", viewModel);
        }

    }
}