namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.BloqueioBeneficiario;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("IndexBloquearBeneficiario", Controller)]
        public ActionResult IndexBloquearBeneficiario()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/BloqueioBeneficiario/Bloqueio/Index.cshtml", ConsultaBloquearBeneficiario(new ConsultaDiariaBloqueioBeneficiarioViewModel()));
        }

        [HttpPost, PermissaoAcesso("IndexBloquearBeneficiario", Controller)]
        public ActionResult ConsultaDiariaSolicitacaoBloquearBeneficiarioPaginacao(ConsultaDiariaBloqueioBeneficiarioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Diaria/BloqueioBeneficiario/Bloqueio/_ResultadoPaginacao.cshtml", ConsultaBloquearBeneficiario(viewModel));
        }

        [HttpPost, PermissaoAcesso("IndexBloquearBeneficiario", Controller)]
        public ActionResult BloquearBeneficiarioPorDevolucaoValor(ConsultaDiariaBloqueioBeneficiarioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _diariaSolicitacaoApp.BloquearBeneficiarioPorDevolucaoValor(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/BloqueioBeneficiario/Bloqueio/_ResultadoPaginacao.cshtml", ConsultaBloquearBeneficiario(viewModel));
        }

        private ConsultaDiariaBloqueioBeneficiarioViewModel ConsultaBloquearBeneficiario(ConsultaDiariaBloqueioBeneficiarioViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaDiariaBloqueioBeneficiarioApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}