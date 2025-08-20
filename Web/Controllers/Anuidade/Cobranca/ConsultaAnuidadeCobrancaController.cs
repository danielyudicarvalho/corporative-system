namespace MVC.Controllers.Anuidade.Cobranca
{
    using Application.ViewModel.Anuidade.Cobranca.Manutencao;
    using Architecture;
    using System.Linq;
    using System.Web.Mvc;

    public partial class AnuidadeCobrancaController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaAnuidadeCobrancaViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Exercicios = _consultaAnuidadeCobrancaApp.ObterExerciciosUtilizados().Select(e => new SelectListItem { Text = e.ToString(), Value = e.ToString() }).ToList()
            };
            return View("~/Views/Anuidade/Cobranca/Manutencao/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaAnuidadeCobrancaPaginacao(ConsultaAnuidadeCobrancaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Anuidade/Cobranca/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaAnuidadeCobrancaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaAnuidadeCobrancaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}