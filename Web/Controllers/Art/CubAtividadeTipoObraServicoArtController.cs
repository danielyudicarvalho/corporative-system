namespace MVC.Controllers.Art
{
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Art.Atividade;
    using Application.Interfaces.Modules.Art.Cub;
    using Application.Interfaces.Modules.Art.Tos;
    using Application.ViewModel.Art.Cub;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities;
    using MVC.Architecture;
    public class CubAtividadeTipoObraServicoArtController : BaseController
    {
        private const string controller = "CubAtividadeTipoObraServicoArt";

        private readonly ICubAtividadeTipoObraServicoArtApplication cubApp;
        private readonly IPesquisaCubAtividadeTipoObraServicoArtApplication pesquisaCubApp;
        private readonly IConsultaAtividadeArtApplication consultaAtividadeApp;
        private readonly IGrupoArtApplication grupoArtApp;
        private readonly ITipoObraServicoArtApplication tipoObraServicoArtApp;

        public CubAtividadeTipoObraServicoArtController(ICubAtividadeTipoObraServicoArtApplication cubApp, IGrupoArtApplication grupoArtApp, IPesquisaCubAtividadeTipoObraServicoArtApplication pesquisaCubApp, IConsultaAtividadeArtApplication consultaAtividadeApp, ITipoObraServicoArtApplication tipoObraServicoArtApp)
        {
            this.cubApp = cubApp;
            this.grupoArtApp = grupoArtApp;
            this.pesquisaCubApp = pesquisaCubApp;
            this.consultaAtividadeApp = consultaAtividadeApp;
            this.tipoObraServicoArtApp = tipoObraServicoArtApp;
        }

        [HttpGet]
        public ActionResult Index()
        {

            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaCubAtividadeTipoObraServicoArtViewModel
            {
                Atividades = consultaAtividadeApp.ObterAtividadesAtivasPorTipoArt(ETipoArt.OBRA_SERVIÇO),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };

            return View("~/Views/Art/Cub/Index.cshtml", viewModel);
        }

        [HttpPost]
        public ActionResult Filtrar(PesquisaCubAtividadeTipoObraServicoArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = pesquisaCubApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Art/Cub/_Filtrar.cshtml", viewModel);
        }


        [HttpGet]
        public ActionResult Inserir()
        {

            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new AssociarCubAtividadeTipoObraServicoArtViewModel
            {
                Atividades = consultaAtividadeApp.ObterAtividadesAtivasPorTipoArt(ETipoArt.OBRA_SERVIÇO),
                GruposArt = grupoArtApp.ObterSelectListItensTodosGrupos()
            };

            return View("~/Views/Art/Cub/Inserir.cshtml", viewModel);
        }

        [HttpPost]
        public ActionResult Inserir(AssociarCubAtividadeTipoObraServicoArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            cubApp.Inserir(viewModel.NovosAssociar, UsuarioLogado);

            EmiteMensagem(cubApp.Entidade.ObterMensagens());

            if (cubApp.Entidade.EhValido) return RedirectToAction("Index");

            viewModel.Atividades = consultaAtividadeApp.ObterAtividadesAtivasPorTipoArt(ETipoArt.OBRA_SERVIÇO);
            viewModel.GruposArt = grupoArtApp.ObterSelectListItensTodosGrupos();

            return View("~/Views/Art/Cub/Inserir.cshtml", viewModel);
        }

        [HttpPost]
        public ActionResult Cancelar(int id, PesquisaCubAtividadeTipoObraServicoArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            cubApp.Cancelar(id, UsuarioLogado);
            if (!cubApp.Entidade.EhValido)
                return AlertErro(cubApp.Entidade.ObterMensagens());

            EmiteMensagem(cubApp.Entidade.ObterMensagens(), true);

            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = pesquisaCubApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Art/Cub/_Filtrar.cshtml", viewModel);
        }

        public ActionResult MontarAssociacao(int atividadeArtID, int subGrupoArtID)
        {
            var viewModel = cubApp.MontarAssociassao(atividadeArtID, subGrupoArtID);

            return PartialView("~/Views/Art/Cub/_NovosAssociar.cshtml", viewModel);
        }

        public JsonResult ObterSubGrupoPorGrupoArt(int grupoArtID)
        {
            var retorno = grupoArtApp.ObterSelect2SubGruposPorGrupo(grupoArtID);
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ObterGrupoSubGrupoObraServicoComplementoAtividade(Select2Query param)
        {
            var retorno = tipoObraServicoArtApp.ObterGrupoSubGrupoObraServicoComplementoAtividade(param);

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

    }
}