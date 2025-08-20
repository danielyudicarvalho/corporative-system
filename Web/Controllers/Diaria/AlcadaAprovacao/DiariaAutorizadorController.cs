namespace MVC.Controllers.Diaria.AlcadaAprovacao
{
    using Application.ViewModel.Diaria.Autorizador;
    using Architecture;
    using Domain.Logic.Entities;
    using System.Web.Mvc;

    public partial class DiariaAlcadaAprovacaoController
    {
        [HttpPost, PermissaoAcesso("InserirAutorizador", controller)]
        public ActionResult InserirAutorizador(InserirDiariaAutorizadorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _diariaAutorizadorApp.Inserir(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return ApresentarMensagem();
        }

        [PermissaoAcesso("InserirAutorizador", controller)]
        public JsonResult ObterCargosAtivosSelect2(Select2Query query)
        {
            return Json(_cargoApp.ObterAtivosPorNomeSelect2(query, UsuarioLogado?.UsuarioID ?? 0), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("InserirAutorizador", controller)]
        public JsonResult ObterCargoAutorizadorAtual()
        {
            return Json(_diariaAutorizadorApp.ObterCargoAutorizadorAtual() ?? string.Empty, JsonRequestBehavior.AllowGet);
        }
    }
}