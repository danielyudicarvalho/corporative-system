using Application.ViewModel.Cadastro.Correios;

namespace MVC.Controllers.Cadastro.Correios
{
    using Architecture;
    using global::AutoMapper;
    using System.Web.Mvc;
    using Business.Logic.Cadastro.Correios;
    using Domain.Logic.Entities.Cadastro.Correios;

    public class ConvenioCorreiosController : BaseController
    {
        private const string controller = "ConvenioCorreios";
        private readonly ConvenioCorreiosBusiness business;

        public ConvenioCorreiosController()
        {
            business = new ConvenioCorreiosBusiness();
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            return View("~/Views/Cadastro/Correios/Index.cshtml", new ConsultaConvenioCorreiosViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult PesquisaMnt(ConsultaConvenioCorreiosViewModel viewModel)
        {
            ConfigurarPesquisa(ref viewModel);
            return PartialView("~/Views/Cadastro/Correios/_ResultadoPesquisa.cshtml", viewModel);
        }

        private void ConfigurarPesquisa(ref ConsultaConvenioCorreiosViewModel viewModel)
        {
            business.PaginaAtual = viewModel.PaginaAtual;
            business.Entidade = Mapper.Map<ConvenioCorreios>(viewModel);
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Convenios = business.Convenios;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            return View("~/Views/Cadastro/Correios/Inserir.cshtml", new ConvenioCorreiosViewModel());
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(ConvenioCorreiosViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("AcessoNegado", "Autenticacao");

            business.Entidade = Mapper.Map<ConvenioCorreios>(viewModel);
                business.UsuarioLogado = UsuarioLogado;
                business.Inserir();
                EmiteMensagem(business.ObterMensagens());

                if (business.EhValido)
                    return RedirectToAction("Index");
            

            return View("~/Views/Cadastro/Correios/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(ConsultaConvenioCorreiosViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("AcessoNegado", "Autenticacao");
            
                business.Entidade = Mapper.Map<ConvenioCorreios>(viewModel);
                business.UsuarioLogado = UsuarioLogado;
                business.Cancelar();
                EmiteMensagem(business.ObterMensagens());
                ConfigurarPesquisa(ref viewModel);
            
            return PartialView("~/Views/Cadastro/Correios/_ResultadoPesquisa.cshtml", viewModel);
        }
    }
}