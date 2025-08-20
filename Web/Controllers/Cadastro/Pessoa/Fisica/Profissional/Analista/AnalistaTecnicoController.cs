namespace MVC.Controllers.Cadastro.Pessoa.Fisica.Profissional.Analista
{
    using System.Web.Mvc;
    using Application.ViewModel.Cadastro.ProfissionalSistema.AnalistaTecnico;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Architecture;
    public partial class AnalistaTecnicoController : BaseController
    {
        private const string controller = "AnalistaTecnico";          
        private readonly IConsultaProfissionalSistemaAnalistaTecnicoApplication consultaAnalistaTecnicoApp;
        private readonly IProfissionalSistemaAutorizacaoAnalistaTecnicoApplication autorizacaoAnalistaTecnicoApp;
        public AnalistaTecnicoController(IConsultaProfissionalSistemaAnalistaTecnicoApplication consultaAnalistaTecnicoApp, IProfissionalSistemaAutorizacaoAnalistaTecnicoApplication autorizacaoAnalistaTecnicoApp)
        {
            this.consultaAnalistaTecnicoApp = consultaAnalistaTecnicoApp;
            this.autorizacaoAnalistaTecnicoApp = autorizacaoAnalistaTecnicoApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/ProfissionalSistema/Analista/Manutencao/Index.cshtml", new ConsultaProfissionalSistemaAnalistaTecnicoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaAnalistaPaginacao(ConsultaProfissionalSistemaAnalistaTecnicoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Analista/Manutencao/_ResultadoPesquisa.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaProfissionalSistemaAnalistaTecnicoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaAnalistaTecnicoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}