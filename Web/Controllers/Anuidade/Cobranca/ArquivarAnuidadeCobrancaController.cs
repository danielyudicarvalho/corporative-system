namespace MVC.Controllers.Anuidade.Cobranca
{
    using Application.ViewModel.Anuidade.Cobranca;
    using Architecture;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities;
    using System.Linq;
    using System.Web.Mvc;

    public partial class AnuidadeCobrancaController
    {
        [HttpPost, PermissaoAcesso("Arquivar", controller)]
        public ActionResult Arquivar(ArquivarAnuidadeCobrancaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizar = _anuidadeCobrancaApp.Arquivar(viewModel, UsuarioLogado);
            if (!viewModelVisualizar.EhValido) return AlertErro(viewModelVisualizar.ObterMensagens());

            EmiteMensagem(viewModelVisualizar.ObterMensagens(), true);
            return PartialView("~/Views/Anuidade/Cobranca/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModelVisualizar));
        }

        [PermissaoAcesso("Arquivar", controller)]
        public JsonResult ObterMotivosArquivar()
        {
            return Json(_processoMotivoApp.ObterAtivosPorAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo.Arquivar).AsEnumerable().Select(x => new Select2 { id = x.ProcessoMotivoID, text = x.Descricao }), JsonRequestBehavior.AllowGet);
        }
    }
}