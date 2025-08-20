namespace MVC.Controllers.Cadastro.Feriado
{
    using Application.ViewModel.Cadastro.Feriado.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class FeriadoAnoController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/Feriado/Ano/Manutencao/Index.cshtml", new ConsultaFeriadoAnoViewModel
            {
                Feriados = _feriadoApp.ObterFeriadosAtivosSemMesDiaSelectListItem(),
                Anos = _feriadoApp.ObterAnosUtilizadosSelectListItem(),
                Meses = _feriadoApp.ObterMesesUtilizadosSelectListItem(),
                Dias = _feriadoApp.ObterDiasUtilizadosSelectListItem(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaFeriadoAnoPaginacao(ConsultaFeriadoAnoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Cadastro/Feriado/Ano/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        private ConsultaFeriadoAnoViewModel Consulta(ConsultaFeriadoAnoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}