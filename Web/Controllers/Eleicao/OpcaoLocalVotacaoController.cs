namespace MVC.Controllers.Eleicao
{
    using Application.ViewModel.Eleicao;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Eleicao;
    using Architecture;
    public class OpcaoLocalVotacaoController : BaseController
    {
        private const string Controller = " OpcaoLocalVotacao";
        private readonly IOpcaoLocalVotacaoApplication opcaoLocalVotacaoApp;
        public OpcaoLocalVotacaoController(IOpcaoLocalVotacaoApplication opcaoLocalVotacaoApp)
        {
            this.opcaoLocalVotacaoApp = opcaoLocalVotacaoApp;
        }

        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viwModel = opcaoLocalVotacaoApp.ObterProfissionalParaRealizarOpcao(UsuarioLogado); 

            if (viwModel.EhValido)
                return View("~/Views/Eleicao/OpcaoLocalVotacao.cshtml",viwModel);

            EmiteMensagem(viwModel.ObterMensagens());

            return RedirectToAction("Index", "Home");
        }

        public ActionResult RealizarOpcao(RealizarOpcaoLocalVotacaoViewModel viewModel)
        {
            viewModel = opcaoLocalVotacaoApp.RealizarOpcao(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            return RedirectToAction("Index", "Home");
        }
    }
}