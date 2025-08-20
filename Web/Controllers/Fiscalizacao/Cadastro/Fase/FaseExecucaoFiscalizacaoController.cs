using Application.ViewModel.Fiscalizacao.Cadastro.Fase;

namespace MVC.Controllers.Fiscalizacao.Cadastro.Fase
{
    using Architecture;
    using global::AutoMapper;
    using System.Web.Mvc;
    using Business.Logic.Fiscalizacao.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao.Cadastro;

    public class FaseExecucaoFiscalizacaoController : BaseController
    {
        private const string controller = "FaseExecucaoFiscalizacao";
        private readonly FaseExecucaoFiscalizacaoBusiness business;

        public FaseExecucaoFiscalizacaoController()
        {
            business = new FaseExecucaoFiscalizacaoBusiness();
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaFaseExecucaoFiscalizacaoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) };

            return View("~/Views/Fiscalizacao/Cadastro/Fase/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller), HttpGet]
        public ActionResult Filtrar(PesquisaFaseExecucaoFiscalizacaoViewModel viewModel)
        {

            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<FaseExecucaoFiscalizacao>(viewModel);
            Pesquisar(ref viewModel);

            return View("~/Views/Fiscalizacao/Cadastro/Fase/_Filtrar.cshtml", viewModel);
        }

        private void Pesquisar(ref PesquisaFaseExecucaoFiscalizacaoViewModel viewModel)
        {
            business.PaginaAtual = viewModel.PaginaAtual;
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Fases = business.Fases;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var vm = new FaseExecucaoFiscalizacaoViewModel();

            return View("~/Views/Fiscalizacao/Cadastro/Fase/Inserir.cshtml", vm);
        }


        [PermissaoAcesso("Inserir", controller)]
        [HttpPost]
        public ActionResult Inserir(FaseExecucaoFiscalizacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<FaseExecucaoFiscalizacao>(viewModel);
            business.Inserir();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");

            return View("~/Views/Fiscalizacao/Cadastro/Fase/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
           
            var viewModel = Mapper.Map<FaseExecucaoFiscalizacaoViewModel>(business.ObterPendente(id));

            if (viewModel == null) return RedirectToAction("Index");

            return View("~/Views/Fiscalizacao/Cadastro/Fase/Inserir.cshtml", viewModel);
        }
        [HttpPost]
        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(FaseExecucaoFiscalizacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<FaseExecucaoFiscalizacao>(viewModel);
            business.Editar();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");


            return View("~/Views/Fiscalizacao/Cadastro/Fase/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(PesquisaFaseExecucaoFiscalizacaoViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Cancelar(id);
            EmiteMensagem(business.ObterMensagens(),true);
            business.Entidade = Mapper.Map<FaseExecucaoFiscalizacao>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Fiscalizacao/Cadastro/Fase/_Filtrar.cshtml", viewModel);
        }
        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(PesquisaFaseExecucaoFiscalizacaoViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Ativar(id);
            EmiteMensagem(business.ObterMensagens(), true);
            business.Entidade = Mapper.Map<FaseExecucaoFiscalizacao>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Fiscalizacao/Cadastro/Fase/_Filtrar.cshtml", viewModel);
        }

    }
}