namespace MVC.Controllers.Reuniao.Votacao
{
    using Architecture;
    using Application.ViewModel.Reuniao.Votacao.Manutencao;
    using System.Web.Mvc;

    public partial class ReuniaoController
    {
        [PermissaoAcesso("EmAndamento", controller)]
        public ActionResult EmAndamento()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _consultaApp.ObterReuniaoEmAndamentoParaUsuarioLogado(UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return View("~/Views/Reuniao/Votacao/Manutencao/EmAndamento/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaReuniaoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };
            return View("~/Views/Reuniao/Votacao/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPaginacao(ConsultaReuniaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Reuniao/Votacao/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterPorFinalidadeReuniaoID(int finalidadeValorID)
        {
            return Json(areaApp.ObterPorFinalidadeReuniaoValorID(finalidadeValorID), JsonRequestBehavior.AllowGet);
        }

        private void Consulta(ref ConsultaReuniaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}