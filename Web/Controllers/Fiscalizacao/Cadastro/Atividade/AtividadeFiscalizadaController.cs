using Application.ViewModel.Fiscalizacao.Cadastro.Atividade;

namespace MVC.Controllers.Fiscalizacao.Cadastro.Atividade
{
    using Architecture;
    using Business.Logic.Fiscalizacao.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao.Cadastro;
    using global::AutoMapper;
    using System.Web.Mvc;

    public class AtividadeFiscalizadaController : BaseController
    {
        private const string controller = "AtividadeFiscalizada";
        private readonly AtividadeFiscalizadaBusiness business;

        public AtividadeFiscalizadaController()
        {
            business = new AtividadeFiscalizadaBusiness();
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaAtividadeFiscalizadaViewModel{ PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) };

            return View("~/Views/Fiscalizacao/Cadastro/Atividade/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller), HttpGet]
        public ActionResult Filtrar(PesquisaAtividadeFiscalizadaViewModel viewModel)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<AtividadeFiscalizada>(viewModel);
            Pesquisar(ref viewModel);

            return View("~/Views/Fiscalizacao/Cadastro/Atividade/_Filtrar.cshtml", viewModel);
        }

        private void Pesquisar(ref PesquisaAtividadeFiscalizadaViewModel viewModel)
        {
            business.PaginaAtual = viewModel.PaginaAtual;
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Atividades = business.Atividades;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var vm = new AtividadeFiscalizadaViewModel();

            return View("~/Views/Fiscalizacao/Cadastro/Atividade/Inserir.cshtml", vm);
        }


        [PermissaoAcesso("Inserir", controller),HttpPost]
        public ActionResult Inserir(AtividadeFiscalizadaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<AtividadeFiscalizada>(viewModel);
            business.Inserir();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");

            return View("~/Views/Fiscalizacao/Cadastro/Atividade/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
           
            var viewModel = Mapper.Map<AtividadeFiscalizadaViewModel>(business.ObterPendente(id));

            if (viewModel == null) return RedirectToAction("Index");

            return View("~/Views/Fiscalizacao/Cadastro/Atividade/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(AtividadeFiscalizadaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<AtividadeFiscalizada>(viewModel);
            business.Editar();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");


            return View("~/Views/Fiscalizacao/Cadastro/Atividade/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(PesquisaAtividadeFiscalizadaViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Cancelar(id);
            EmiteMensagem(business.ObterMensagens(),true);
            business.Entidade = Mapper.Map<AtividadeFiscalizada>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Fiscalizacao/Cadastro/Atividade/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(PesquisaAtividadeFiscalizadaViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Ativar(id);
            EmiteMensagem(business.ObterMensagens(), true);
            business.Entidade = Mapper.Map<AtividadeFiscalizada>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Fiscalizacao/Cadastro/Atividade/_Filtrar.cshtml", viewModel);
        }

    }
}