namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.BloqueioBeneficiario;
    using Application.ViewModel.Diaria.Solicitacao.Visualizar;
    using Architecture;
    using System;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("IndexDesbloquearBeneficiario", Controller)]
        public ActionResult IndexDesbloquearBeneficiario()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/BloqueioBeneficiario/Desbloqueio/Index.cshtml", ConsultaDesbloquearBeneficiario(new ConsultaDiariaBloqueioBeneficiarioViewModel()));
        }

        [HttpPost, PermissaoAcesso("IndexDesbloquearBeneficiario", Controller)]
        public ActionResult ConsultaDiariaSolicitacaoDesbloquearBeneficiarioPaginacao(ConsultaDiariaBloqueioBeneficiarioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Diaria/BloqueioBeneficiario/Desbloqueio/_ResultadoPaginacao.cshtml", ConsultaDesbloquearBeneficiario(viewModel));
        }

        [HttpPost, PermissaoAcesso("IndexDesbloquearBeneficiario", Controller)]
        public ActionResult DesbloquearBeneficiarioPorDevolucaoValor(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _diariaSolicitacaoApp.DesbloquearBeneficiarioPorDevolucaoValor(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModel, EAbaPainelVisualizacaoDiaria.Bloqueio));
        }

        private ConsultaDiariaBloqueioBeneficiarioViewModel ConsultaDesbloquearBeneficiario(ConsultaDiariaBloqueioBeneficiarioViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaDiariaDesbloqueioBeneficiarioApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}