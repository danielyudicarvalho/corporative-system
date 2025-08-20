namespace MVC.Controllers.RecuperacaoCredito
{
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Fiscalizacao.Cadastro;
    using Application.Interfaces.Modules.Processo.AutoInfracao;
    using Application.Interfaces.Modules.RecuperacaoCredito;
    using Application.Interfaces.Modules.RecuperacaoCredito.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class RecuperacaoCreditoController : BaseController
    {
        private const string controller = "RecuperacaoCredito";
        private readonly IRecuperacaoCreditoApplication _recuperacaoCreditoApp;
        private readonly IPessoaApplication _pessoaApp;
        private readonly IProcessoAutoInfracaoApplication _processoAIApp;
        private readonly IPenalidadeApplication _penalidadeApp;
        private readonly IUsuarioApplication _usuarioApp;
        private readonly IConsultaRecuperacaoCreditoApplication _consultaApp;
        private readonly IConsultaInteressadoRecuperacaoCreditoApplication _consultaInteressadoApp;

        public RecuperacaoCreditoController(IRecuperacaoCreditoApplication recuperacaoCreditoApp, IPessoaApplication pessoaApp, IProcessoAutoInfracaoApplication processoAiApp,
            IPenalidadeApplication penalidadeApp, IUsuarioApplication usuarioApp, IConsultaRecuperacaoCreditoApplication consultaApp, IConsultaInteressadoRecuperacaoCreditoApplication consultaInteressadoApp)
        {
            _recuperacaoCreditoApp = recuperacaoCreditoApp;
            _pessoaApp = pessoaApp;
            _processoAIApp = processoAiApp;
            _penalidadeApp = penalidadeApp;
            _usuarioApp = usuarioApp;
            _consultaApp = consultaApp;
            _consultaInteressadoApp = consultaInteressadoApp;
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _recuperacaoCreditoApp.Cancelar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/RecuperacaoCredito/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModel));
        }
    }
}