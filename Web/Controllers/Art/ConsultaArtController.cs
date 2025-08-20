namespace MVC.Controllers.Art
{
    using Architecture;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Art;
    using Application.ViewModel.Art;
    using Domain.Logic.Entities;
    using Application.Interfaces.Modules.Art.Tos;
    using Application.Interfaces.Modules.Art.Atividade;
    public class ConsultaArtController : BaseController
    {
        private const string controller = "ConsultaArt";

        private readonly IConsultaArtApplication consultaArtApp;
        private readonly ITipoObraServicoArtApplication tipoObraServicoArtApp;
        private readonly IConsultaAtividadeArtApplication consultaAtividadeArtApp;

        public ConsultaArtController(IConsultaArtApplication consultaArtApp, ITipoObraServicoArtApplication tipoObraServicoArtApp, IConsultaAtividadeArtApplication consultaAtividadeArtApp)
        {
            this.consultaArtApp = consultaArtApp;
            this.tipoObraServicoArtApp = tipoObraServicoArtApp;
            this.consultaAtividadeArtApp = consultaAtividadeArtApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaArtViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) };
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Art"));


            viewModel.AtividadesArt = consultaAtividadeArtApp.ObterAtividadesUtilizadasEmArt();

            return View("~/Views/Art/Consulta/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller), HttpPost]
        public ActionResult Filtrar(PesquisaArtViewModel viewModel)
        {

            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Pesquisar(ref viewModel);

            return View("~/Views/Art/Consulta/_Filtrar.cshtml", viewModel);
        }

        private void Pesquisar(ref PesquisaArtViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaArtApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Art"));
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterGrupoSubGrupoObraServicoComplementoAtividade(Select2Query param)
        {
            var retorno = tipoObraServicoArtApp.ObterGrupoSubGrupoObraServicoComplementoAtividade(param);

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

    }
}