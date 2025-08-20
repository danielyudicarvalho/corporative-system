namespace MVC.Controllers.Financeiro.Boleto
{
    using Application.ViewModel.Financeiro.Boleto;
    using Architecture;
    using System.Linq;
    using System.Web.Mvc;

    public partial class BoletoController
    {
        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaBoletoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) };
            if (!UsuarioLogado.EhFuncionarioDoCrea)
            {
                viewModel.Servicos = _servicoApp.ObterServicosQueGeraramBoletoPorInteressado(UsuarioLogado.PessoaJuridicaID ?? UsuarioLogado.PessoaID).ToList();
                return View("~/Views/Financeiro/Boleto/Manutencao/Interessado/Index.cshtml", viewModel);
            }

            viewModel.Servicos = _servicoApp.ObterServicosQueGeraramBoleto();
            viewModel.EhExterno = false;
            return View("~/Views/Financeiro/Boleto/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaBoletoPaginacao(ConsultaBoletoViewModel viewModel, int paginaAtual = 1)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Financeiro/Boleto/Manutencao/_ResultadoPesquisa.cshtml", Consulta(viewModel));
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaBoletoInteressadoPaginacao(ConsultaBoletoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Financeiro/Boleto/Manutencao/Interessado/_ResultadoPesquisa.cshtml", ConsultaInteressado(viewModel));
        }

        private ConsultaBoletoViewModel ConsultaInteressado(ConsultaBoletoViewModel viewModel)
        {
            viewModel = _consultaBoletoInteressadoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
        private ConsultaBoletoViewModel Consulta(ConsultaBoletoViewModel viewModel)
        {
            viewModel = _consultaBoletoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}