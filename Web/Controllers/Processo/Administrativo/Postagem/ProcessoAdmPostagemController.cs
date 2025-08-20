namespace MVC.Controllers.Processo.Administrativo.Postagem
{
    using Application.Interfaces.Modules.Administracao.Servico;
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Cadastro.Correios;
    using Application.Interfaces.Modules.Processo.Administrativo.ControlePostagem;
    using Application.Interfaces.Modules.Processo.Administrativo.ControlePostagem.Manutencao;
    using Application.ViewModel.Processo.Administrativo.Postagem.Consulta;
    using Architecture;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Autenticacao;

    public partial class ProcessoAdmPostagemController : BaseController
    {
        private const string controller = "ProcessoAdmPostagem";
        private readonly IProcessoAdmPostagemApplication _processoAdmPostagemApp;
        private readonly IConsultaProcessoAdmVincularPostagemApplication _consultaProcessoAdmVincularPostagemApp;
        private readonly IConsultaControlePostagemProcessoAdmApplication _consultaApp;
        private readonly IMotivoDevolucaoArApplication _devolucaoArApp;
        private readonly IAreaApplication _areaApp;
        private readonly IMotivoDevolucaoArApplication _motivoDevolucaoArApp;
        private readonly IServicoApplication _servicoApp;
        private readonly IUsuarioApplication _usuarioApp;

        public ProcessoAdmPostagemController(IConsultaControlePostagemProcessoAdmApplication consultaApp, IMotivoDevolucaoArApplication devolucaoArApp,
            IConsultaProcessoAdmVincularPostagemApplication consultaProcessoAdmVincularPostagemApp, IProcessoAdmPostagemApplication processoAdmPostagemApp,
            IAreaApplication areaApp, IMotivoDevolucaoArApplication motivoDevolucaoArApp, IServicoApplication servicoApp, IUsuarioApplication usuarioApp)
        {
            _consultaApp = consultaApp;
            _devolucaoArApp = devolucaoArApp;
            _processoAdmPostagemApp = processoAdmPostagemApp;
            _areaApp = areaApp;
            _motivoDevolucaoArApp = motivoDevolucaoArApp;
            _servicoApp = servicoApp;
            _usuarioApp = usuarioApp;
            _consultaProcessoAdmVincularPostagemApp = consultaProcessoAdmVincularPostagemApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaProcessoAdmPostagemViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Motivos = _devolucaoArApp.ObterMotivosUtilizadosEmProcessoAdmPostagemSelectListItem(),
                Areas = _areaApp.ObterAreasVinculadasAControleDePostagemNoProcessoAdm(),
                Usuarios = _usuarioApp.ObterUsuariosQueCadastraramDocumentoDoProcessoAdmQueEstaoNoControleDePostagem()

            };
            return View("~/Views/Processo/Administrativo/Postagem/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPostagemPaginacao(ConsultaProcessoAdmPostagemViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Processo/Administrativo/Postagem/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAdmPostagemApp.ObterParaVisualizar(id);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/Processo/Administrativo/Postagem/Visualizar/Visualizar.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaProcessoAdmPostagemViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}