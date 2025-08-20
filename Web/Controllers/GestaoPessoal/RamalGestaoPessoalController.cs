namespace MVC.Controllers.GestaoPessoal.Colaborador
{
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.GestaoPessoal.Ramal;
    using Application.ViewModel.GestaoPessoal.Ramal.Manutencao;
    using Architecture;
    using Domain.Logic.Entities;
    using System.Linq;
    using System.Web.Mvc;

    public class RamalGestaoPessoalController : BaseController
    {
        private const string _controller = "RamalGestaoPessoal";
        private readonly IAreaApplication _areaApp;
        private readonly IConsultaRamalGestaoPessoalApplication _consultaRamalGestaoPessoalApp;

        public RamalGestaoPessoalController(IConsultaRamalGestaoPessoalApplication consultaRamalGestaoPessoalApp, IAreaApplication areaApp)
        {
            _consultaRamalGestaoPessoalApp = consultaRamalGestaoPessoalApp;
            _areaApp = areaApp;
        }

        [PermissaoAcesso("Index", _controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/GestaoPessoal/Ramal/Manutencao/Index.cshtml", new ConsultaRamalGestaoPessoalViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller),
                AreasPai = _areaApp.ObterAreasPaiAtivas(),
                Areas = _areaApp.ObterAreasAtivas()
            });
        }

        [HttpPost, PermissaoAcesso("Index", _controller)]
        public ActionResult ConsultaRamalPaginacao(ConsultaRamalGestaoPessoalViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/GestaoPessoal/Ramal/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        [PermissaoAcesso("Index", _controller)]
        public JsonResult ObterAreasFilhas(int id)
        {
            return Json(_areaApp.ObterAreasFilhasAtivasSelect2(id, UsuarioLogado?.UsuarioID ?? 0), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", _controller)]
        public JsonResult ObterAreasAtivas()
        {
            return Json(_areaApp.ObterAreasAtivas().AsEnumerable().Select(x => new Select2(x.AreaID, x.DescricaoComSigla)), JsonRequestBehavior.AllowGet);
        }

        private ConsultaRamalGestaoPessoalViewModel Consulta(ConsultaRamalGestaoPessoalViewModel viewModel)
        {
            viewModel = _consultaRamalGestaoPessoalApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return viewModel;
        }
    }
}