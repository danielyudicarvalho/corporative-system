namespace MVC.Controllers.Art
{
    using Application.Interfaces.Modules.Art.ArtSubstituicao;
    using Application.ViewModel.Art.ArtSubstituicao;
    using Architecture;
    using System.Web.Mvc;

    public class ArtSubstituicaoController : BaseController
    {
        private const string controller = "ArtSubstituicao";
        private readonly IArtSubstituicaoApplication _artSubstituicaoApp;
        private readonly IConsultaArtSubstituicaoApplication _consultaArtSubstituicaoApp;

        public ArtSubstituicaoController(IArtSubstituicaoApplication artSubstituicaoApp, IConsultaArtSubstituicaoApplication consultaArtSubstituicaoApp)
        {
            _artSubstituicaoApp = artSubstituicaoApp;
            _consultaArtSubstituicaoApp = consultaArtSubstituicaoApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Art/ArtSubstituicao/Index.cshtml", new ConsultaArtSubstituicaoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                CpfProfissional = UsuarioLogado.EhFuncionarioDoCrea ? null : UsuarioLogado.CPF,
                NomeProfissional = UsuarioLogado.EhFuncionarioDoCrea ? null : UsuarioLogado.Nome
            });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaSubstituicaoPaginacao(ConsultaArtSubstituicaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Art/ArtSubstituicao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        [PermissaoAcesso("AnalisarSubstituicao", controller)]
        public ActionResult AnalisarSubstituicao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _artSubstituicaoApp.ObterParaAnalisar(id, UsuarioLogado);
            if (viewModel.EhValido) return View("~/Views/Art/ArtSubstituicao/AnalisarSubstituicao.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("AnalisarSubstituicao", controller)]
        public ActionResult AnalisarSubstituicao(AnaliseArtSubstituicaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _artSubstituicaoApp.DeferirOuIndeferirSubstituicao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Art/ArtSubstituicao/AnalisarSubstituicao.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _artSubstituicaoApp.ObterParaVisualizar(id, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }

            viewModel.UsuarioLogado = UsuarioLogado;
            return View("~/Views/Art/ArtSubstituicao/Visualizar.cshtml", viewModel);
        }

        private ConsultaArtSubstituicaoViewModel Consulta(ConsultaArtSubstituicaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaArtSubstituicaoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}