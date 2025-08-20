namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Processo.Administrativo;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ProcessoAdministrativoController
    {
        [PermissaoAcesso("ArquivarDesarquivar", controller)]
        public JsonResult ObterMotivosArquivarDesarquivar(ESituacaoProcessoAdministrativo situacaoProcessoAdministrativo)
        {
            var motivos = Enumerable.Empty<Select2>();

            if (UsuarioEstaLogado)
            {
                EAcaoProcessoAdministrativo acao = 0;

                switch (situacaoProcessoAdministrativo)
                {
                    case ESituacaoProcessoAdministrativo.ATIVO:
                        acao = EAcaoProcessoAdministrativo.Arquivar;
                        break;
                    case ESituacaoProcessoAdministrativo.ARQUIVADO:
                        acao = EAcaoProcessoAdministrativo.Desarquivar;
                        break;
                }

                if (acao != 0)
                {
                    motivos = _processoMotivoApp.ObterAtivosPorAcaoProcessoAdministrativo(acao).AsEnumerable().Select(x => new Select2 { id = x.ProcessoMotivoID, text = x.Descricao });
                }
            }

            return Json(motivos, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("ArquivarDesarquivar", controller)]
        public ActionResult Arquivar(ArquivarDesarquivarProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAdministrativoApp.Arquivar(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.ProcessoAdministrativoID));
        }

        [HttpPost, PermissaoAcesso("ArquivarDesarquivar", controller)]
        public ActionResult Desarquivar(ArquivarDesarquivarProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAdministrativoApp.Desarquivar(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.ProcessoAdministrativoID));
        }
    }
}