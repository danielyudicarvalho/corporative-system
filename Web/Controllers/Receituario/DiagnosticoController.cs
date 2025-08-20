using Application.ViewModel.Receituario.Diagnostico;
using Domain.Logic.Entities.Receituario;

namespace MVC.Controllers.Receituario
{
    using Architecture;
    using global::AutoMapper;
    using System.Web.Mvc;
    using Business.Logic.Receiturario;

    public class DiagnosticoController : BaseController
    {
        private const string controller = "Diagnostico";
        private readonly DiagnosticoBusiness business;

        public DiagnosticoController()
        {
            business = new DiagnosticoBusiness();
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaDiagnosticoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) };

            return View("~/Views/Receituario/Diagnostico/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller), HttpGet]
        public ActionResult Filtrar(PesquisaDiagnosticoViewModel viewModel)
        {

            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Diagnostico>(viewModel);
            Pesquisar(ref viewModel);

            return View("~/Views/Receituario/Diagnostico/_Filtrar.cshtml", viewModel);
        }

        private void Pesquisar(ref PesquisaDiagnosticoViewModel viewModel)
        {
            business.PaginaAtual = viewModel.PaginaAtual;
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Diagnosticos = business.Diagnosticos;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var vm = new DiagnosticoViewModel();

            return View("~/Views/Receituario/Diagnostico/Inserir.cshtml", vm);
        }


        [PermissaoAcesso("Inserir", controller),HttpPost]
        public ActionResult Inserir(DiagnosticoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Diagnostico>(viewModel);
            business.Inserir();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");

            return View("~/Views/Receituario/Diagnostico/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
           
            var viewModel = Mapper.Map<DiagnosticoViewModel>(business.Obter(id));

            if (viewModel == null) return RedirectToAction("Index");
           

            return View("~/Views/Receituario/Diagnostico/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(DiagnosticoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Diagnostico>(viewModel);
            business.Editar();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");
          
            return View("~/Views/Receituario/Diagnostico/Inserir.cshtml", viewModel);
        }


        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(PesquisaDiagnosticoViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Cancelar(id);
            EmiteMensagem(business.ObterMensagens(),true);
            business.Entidade = Mapper.Map<Diagnostico>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Receituario/Diagnostico/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(PesquisaDiagnosticoViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Ativar(id);
            EmiteMensagem(business.ObterMensagens(), true);
            business.Entidade = Mapper.Map<Diagnostico>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Receituario/Diagnostico/_Filtrar.cshtml", viewModel);
        }

    }
}