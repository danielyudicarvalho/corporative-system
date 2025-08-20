namespace MVC.Controllers.Fiscalizacao.Cadastro.MotivoFiscalizacao
{
    using System.Linq;
    using Domain.Logic.ConstantTypes;
    using Application.Interfaces.Modules.Cadastro;
    using Business.Logic.Fiscalizacao.Cadastro;
    using AutoMapper;
    using Architecture;
    using System.Web.Mvc;
    using Application.ViewModel.Fiscalizacao.Cadastro.MotivoFiscalizacao;
    public class MotivoFiscalizacaoController : BaseController
    {
        private const string controller = "MotivoFiscalizacao";
        private readonly MotivoFiscalizacaoBusiness business;
        private readonly IValorApplication valorApp;

        public MotivoFiscalizacaoController(IValorApplication valorApp)
        {
            this.valorApp = valorApp;
            business = new MotivoFiscalizacaoBusiness();
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaMotivoFiscalizacaoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) };

            return View("~/Views/Fiscalizacao/Cadastro/MotivoFiscalizacao/Index.cshtml", viewModel);
        }

        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Filtrar(PesquisaMotivoFiscalizacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Domain.Logic.Entities.Fiscalizacao.Cadastro.MotivoFiscalizacao>(viewModel);
            Pesquisar(ref viewModel);

            return View("~/Views/Fiscalizacao/Cadastro/MotivoFiscalizacao/_Filtrar.cshtml", viewModel);
        }

        private void Pesquisar(ref PesquisaMotivoFiscalizacaoViewModel viewModel)
        {
            business.PaginaAtual = viewModel.PaginaAtual;
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Motivos = business.Motivos;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            var vm = new MotivoFiscalizacaoViewModel{TiposRestricoes =  valorApp.ObterPorTipo(ETipo.Tipo_Restrição).ToList()};

            return View("~/Views/Fiscalizacao/Cadastro/MotivoFiscalizacao/Inserir.cshtml", vm);
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(MotivoFiscalizacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Domain.Logic.Entities.Fiscalizacao.Cadastro.MotivoFiscalizacao>(viewModel);
            business.Inserir();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");

            viewModel.TiposRestricoes = valorApp.ObterPorTipo(ETipo.Tipo_Restrição).ToList();

            return View("~/Views/Fiscalizacao/Cadastro/MotivoFiscalizacao/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            var viewModel = Mapper.Map<MotivoFiscalizacaoViewModel>(business.ObterPendente(id));

            if (viewModel == null)
                return RedirectToAction("Index");

            viewModel.TiposRestricoes = valorApp.ObterPorTipo(ETipo.Tipo_Restrição).ToList();

            return View("~/Views/Fiscalizacao/Cadastro/MotivoFiscalizacao/Inserir.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(MotivoFiscalizacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Domain.Logic.Entities.Fiscalizacao.Cadastro.MotivoFiscalizacao>(viewModel);
            business.Editar();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");

            viewModel.TiposRestricoes = valorApp.ObterPorTipo(ETipo.Tipo_Restrição).ToList();

            return View("~/Views/Fiscalizacao/Cadastro/MotivoFiscalizacao/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(PesquisaMotivoFiscalizacaoViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Cancelar(id);
            EmiteMensagem(business.ObterMensagens(), true);
            business.Entidade = Mapper.Map<Domain.Logic.Entities.Fiscalizacao.Cadastro.MotivoFiscalizacao>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Fiscalizacao/Cadastro/MotivoFiscalizacao/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(PesquisaMotivoFiscalizacaoViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Ativar(id);
            EmiteMensagem(business.ObterMensagens(), true);
            business.Entidade = Mapper.Map<Domain.Logic.Entities.Fiscalizacao.Cadastro.MotivoFiscalizacao>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Fiscalizacao/Cadastro/MotivoFiscalizacao/_Filtrar.cshtml", viewModel);
        }
    }
}