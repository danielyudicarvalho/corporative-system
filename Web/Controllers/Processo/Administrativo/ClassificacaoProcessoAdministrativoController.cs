namespace MVC.Controllers.Processo.Administrativo
{
    using System.Web.Mvc;
    using Architecture;
    using Application.ViewModel.Processo.Administrativo.Classificacao;
    public partial class ProcessoAdministrativoController
    {
        [HttpGet, PermissaoAcesso("NovaClassificacao", controller)]
        public ActionResult NovaClassificacao(int id, int servicoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaClassificacaoProcessoAdmViewModel
            {
                ProcessoAdministrativoID = id,
                ServicoID = servicoID,
                Classificacoes = _classificacaoProcessoAdmApp.ObterClassificacoesPorServicoID(servicoID)
            };

            return View("~/Views/Processo/Administrativo/Classificacao/Index.cshtml",viewModel);
        }

        [HttpPost, PermissaoAcesso("NovaClassificacao", controller)]
        public ActionResult NovaClassificacao(NovaClassificacaoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _classificacaoProcessoAdmApp.Nova(viewModel,UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(),true);

            var viewModelRetorno = new ConsultaClassificacaoProcessoAdmViewModel
            {
                Classificacoes = _classificacaoProcessoAdmApp.ObterClassificacoesPorServicoID(viewModel.ServicoID)
            };

            return PartialView("~/Views/Processo/Administrativo/Classificacao/_ResultadoConsulta.cshtml", viewModelRetorno);
        }

    }
}