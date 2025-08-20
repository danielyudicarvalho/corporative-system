namespace MVC.Controllers.Anuidade.Cobranca
{
    using Application.ViewModel.Anuidade.Cobranca.Gerar;
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using System.Linq;
    using System.Web.Mvc;

    public partial class AnuidadeCobrancaController
    {
        [PermissaoAcesso("Gerar", controller)]
        public ActionResult Gerar()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new GerarCobrancaAnuidadeViewModel();
            viewModel.ConfigurarExercico();

            return View("~/Views/Anuidade/Cobranca/Gerar/Gerar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Gerar", controller)]
        public ActionResult Gerar(GerarCobrancaAnuidadeViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _anuidadeCobrancaApp.GerarCobrancas(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Anuidade/Cobranca/Gerar/_ResultadoPaginacao.cshtml", PesquisaEmpresaProfissional(viewModel));
        }

        [PermissaoAcesso("Gerar", controller)]
        public ActionResult PesquisaEmpresaProfissionalPaginacao(GerarCobrancaAnuidadeViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Anuidade/Cobranca/Gerar/_ResultadoPaginacao.cshtml", PesquisaEmpresaProfissional(viewModel));
        }

        [PermissaoAcesso("Gerar", controller)]
        public JsonResult ObterExerciciosAnuidadeEmAberto(ETipoPessoa tipoPessoa)
        {
            return Json(_anuidadeApp.ObterExerciciosEmAbertoParaGerarCobrancaAnuidade(tipoPessoa).Select(e => new Select2(e, e)), JsonRequestBehavior.AllowGet);
        }

        private GerarCobrancaAnuidadeViewModel PesquisaEmpresaProfissional(GerarCobrancaAnuidadeViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _pesquisaEmpresaProfissionalApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.ConfigurarExercico();
            return viewModel;
        }
    }
}