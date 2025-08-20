using Application.ViewModel.Receituario.Produto;
using Domain.Logic.Entities.Receituario;

namespace MVC.Controllers.Receituario
{
    using Architecture;
    using global::AutoMapper;
    using System.Web.Mvc;
    using Business.Logic.Receiturario;

    public class ProdutoComercialController : BaseController
    {
        private const string controller = "ProdutoComercial";
        private readonly ProdutoComercialBusiness business;

        public ProdutoComercialController()
        {
            business = new ProdutoComercialBusiness();
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaProdutoComercialViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) };

            return View("~/Views/Receituario/Produto/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller), HttpGet]
        public ActionResult Filtrar(PesquisaProdutoComercialViewModel viewModel)
        {

            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<ProdutoComercial>(viewModel);
            Pesquisar(ref viewModel);

            return View("~/Views/Receituario/Produto/_Filtrar.cshtml", viewModel);
        }

        private void Pesquisar(ref PesquisaProdutoComercialViewModel viewModel)
        {
            business.PaginaAtual = viewModel.PaginaAtual;
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Produtos = business.Produtos;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()

        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var vm = new ProdutoComercialViewModel();
            CarregarViewModel(ref vm);

            return View("~/Views/Receituario/Produto/Inserir.cshtml", vm);
        }


        [PermissaoAcesso("Inserir", controller)]
        [HttpPost]
        public ActionResult Inserir(ProdutoComercialViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<ProdutoComercial>(viewModel);
            business.Inserir();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");


            CarregarViewModel(ref viewModel);

            return View("~/Views/Receituario/Produto/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {

            var viewModel = Mapper.Map<ProdutoComercialViewModel>(business.Obter(id));

            if (viewModel == null) return RedirectToAction("Index");


            CarregarViewModel(ref viewModel);
            return View("~/Views/Receituario/Produto/Inserir.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(ProdutoComercialViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<ProdutoComercial>(viewModel);
            business.Editar();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");

            CarregarViewModel(ref viewModel);

            return View("~/Views/Receituario/Produto/Inserir.cshtml", viewModel);
        }


        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(PesquisaProdutoComercialViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Cancelar(id);
            EmiteMensagem(business.ObterMensagens(), true);
            business.Entidade = Mapper.Map<ProdutoComercial>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Receituario/Produto/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(PesquisaProdutoComercialViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Ativar(id);
            EmiteMensagem(business.ObterMensagens(), true);
            business.Entidade = Mapper.Map<ProdutoComercial>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Receituario/Produto/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            var viewModel = new VisualizarProdutoComercialViewModel { ProdutoComercial = business.Obter(id) };
            viewModel.CulturaDiagnosticoViewModel = new ProdutoCulturaDiagnosticoViewModel
            {
                CulturasAgronomicas = new CulturaBusiness().ObterTodasAtivas(),
                Diagnosticos = new DiagnosticoBusiness().ObterTodosAtivos(),
                CulturasDiagnosticos = viewModel.ProdutoComercial.ProdutoCulturaDiagnosticos,
                CodigoProdutoIagroID =  viewModel.ProdutoComercial.CodigoProdutoIagroID
                
            };

            return View("~/Views/Receituario/Produto/Visualizar.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult AssociarCulturaDiagnostico(ProdutoCulturaDiagnosticoViewModel viewModel)
        {
            var culturaDiagnosticoBusiness = new ProdutoCulturaDiagnosticoBusiness();
            culturaDiagnosticoBusiness.Entidade = Mapper.Map<ProdutoCulturaDiagnostico>(viewModel);
            culturaDiagnosticoBusiness.UsuarioLogado = UsuarioLogado;
            culturaDiagnosticoBusiness.Inserir();

            if (!culturaDiagnosticoBusiness.EhValido)
                return AlertErro(culturaDiagnosticoBusiness.ObterMensagens());

            EmiteMensagem(culturaDiagnosticoBusiness.ObterMensagens(), true);
            viewModel.CulturasDiagnosticos = culturaDiagnosticoBusiness.ObterTodos(viewModel.CodigoProdutoIagroID);

            return View("~/Views/Receituario/Produto/_CulturaDiagnostico.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public PartialViewResult AtivarCancelarCulturaDiagnostico(ProdutoCulturaDiagnosticoViewModel viewModel)
        {
            var culturaDiagnosticoBusiness = new ProdutoCulturaDiagnosticoBusiness();
            culturaDiagnosticoBusiness.UsuarioLogado = UsuarioLogado;
            culturaDiagnosticoBusiness.Entidade = Mapper.Map<ProdutoCulturaDiagnostico>(viewModel);
            culturaDiagnosticoBusiness.AtivarCancelar();
        
            EmiteMensagem(culturaDiagnosticoBusiness.ObterMensagens(), true);

             viewModel.CulturasDiagnosticos = culturaDiagnosticoBusiness.ObterTodos(viewModel.CodigoProdutoIagroID);

            return PartialView("~/Views/Receituario/Produto/_CulturaDiagnostico.cshtml", viewModel);
        }


        private void CarregarViewModel(ref ProdutoComercialViewModel viewModel)
        {
            viewModel.Unidades = new UnidadeMedidaAgrotoxicoBusiness().ObterTodasAtivas();
            viewModel.ClassesAgronomicas = new ClasseAgronomicaBusiness().ObterTodasAtivas();
            viewModel.ClasseToxicologicas = new ClasseToxicologicaBusiness().ObterTodosAtivos();
        }

    }
}