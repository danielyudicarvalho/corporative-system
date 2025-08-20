namespace MVC.Controllers.Processo.Administrativo
{
    using System.Web.Mvc;
    using Architecture;
    using System.Linq;
    using Application.ViewModel.Processo.Administrativo;
    using Domain.Logic.Entities;
    using Application.Interfaces.Modules.Processo.Administrativo;

    public partial class ProcessoAdministrativoController
    {
        private readonly ITipoPublicacaoProcessoAdmApplication _tipoPublicacaoProcessoAdmApp;

        [HttpPost, PermissaoAcesso("AssociarTipoPublicacao", controller)]
        public ActionResult AssociarTipoPublicacao(NovoProcessoAdmTipoPublicacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.EstadoValidoAssociar();
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            viewModel = _processoAdministrativoApp.AssociarTipoPublicacao(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaTipoPublicacoes.cshtml", PrepararVisualizacao(viewModel.ProcessoAdministrativoID));
        }

        [PermissaoAcesso("AssociarTipoPublicacao", controller)]
        public JsonResult ObterTipoPublicacoesProcessoAdmAtivas()
        {
            var tipoPublicacoes = Enumerable.Empty<Select2>();

            if (UsuarioEstaLogado)
                tipoPublicacoes = _tipoPublicacaoProcessoAdmApp.ObterAtivas().Select(x => new Select2 { id = x.TipoPublicacaoProcessoAdmID, text = x.Descricao });

            return Json(tipoPublicacoes, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("ExcluirTipoPublicacao", controller)]
        public ActionResult ExcluirTipoPublicacao(ProcessoAdmTipoPublicacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAdministrativoApp.ExcluirTipoPublicacao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaTipoPublicacoes.cshtml", PrepararVisualizacao(viewModel.ProcessoAdministrativoID));
        }

        [HttpPost, PermissaoAcesso("AtivarTipoPublicacao", controller)]
        public ActionResult AtivarTipoPublicacao(ProcessoAdmTipoPublicacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAdministrativoApp.AtivarTipoPublicacao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaTipoPublicacoes.cshtml", PrepararVisualizacao(viewModel.ProcessoAdministrativoID));
        }
    }
}