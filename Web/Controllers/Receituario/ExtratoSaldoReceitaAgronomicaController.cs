namespace MVC.Controllers.Receituario
{
    using Application.ViewModel.Receituario;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using System.Web.Mvc;

    public partial class ReceitaAgronomicaController
    {
        [PermissaoAcesso("ExtratoEmissaoReceituarioBloco", controller)]
        public ActionResult ExtratoEmissaoReceituarioBloco()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("SessaoExpirada", "Autenticacao");

            return View("~/Views/Receituario/ExtratoEmissaoReceituarioBloco.cshtml", new GerarExtratoEmissaoReceituarioBlocoViewModel { UsuarioLogado = UsuarioLogado });
        }

        [HttpPost, PermissaoAcesso("ExtratoEmissaoReceituarioBloco", controller)]
        public ActionResult ExtratoEmissaoReceituarioBloco(GerarExtratoEmissaoReceituarioBlocoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("SessaoExpirada", "Autenticacao");

            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = profissionalSistemaApp.GerarRelatorioExtratoEmissaoReceituarioBloco(viewModel, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                if (viewModel.FormatoImpressao == EFormatoImpressaoPdfExcel.PDF) return AlertErro(viewModel.ObterMensagens());

                EmiteMensagem(viewModel.ObterMensagens());
                if (!viewModel.ProfissionalSistemaID.HasValue) return View("~/Views/Receituario/ExtratoEmissaoReceituarioBloco.cshtml", viewModel);

                profissionalSistemaApp.Obter(viewModel.ProfissionalSistemaID.Value);
                viewModel.Profissionais.Add(new SelectListItem { Value = viewModel.ProfissionalSistemaID.ToString(), Text = profissionalSistemaApp.Entidade.ToString(), Selected = true });
                return View("~/Views/Receituario/ExtratoEmissaoReceituarioBloco.cshtml", viewModel);
            }

            if (viewModel.FormatoImpressao != EFormatoImpressaoPdfExcel.PDF) return new EmitirRelatorio(viewModel.EmissorDeRelatorio);

            AdicionarRelatorioNaSessao(viewModel.EmissorDeRelatorio);
            return PartialView("_ImprimirRelatorio");
        }
    }
}