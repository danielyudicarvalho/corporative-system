namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Processo.Administrativo.NivelAcesso;
    using System.Web.Mvc;
    using Architecture;
    using Application.ViewModel.Processo.Administrativo.Visualizar;
    public partial class ProcessoAdministrativoController 
    {
        
        [HttpPost]
        [PermissaoAcesso("AdicionarUsuario", controller)]
        public ActionResult AdicionarUsuario(AdicionarUsuarioNivelAcessoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdministrativoApp.AdicionarUsuario(viewModel,UsuarioLogado);
            if (!_processoAdministrativoApp.Entidade.EhValido)
                return AlertErro(_processoAdministrativoApp.Entidade.ObterMensagens());

           EmiteMensagem(_processoAdministrativoApp.Entidade.ObterMensagens(),true);

            var viewVisualizar = PrepararVisualizacao(_processoAdministrativoApp.Entidade.ProcessoAdministrativoID);

            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaNiveisAcesso.cshtml", viewVisualizar);
        }
        [HttpGet]
        [PermissaoAcesso("ExcluirUsuario", controller)]
        public ActionResult ExcluirUsuario(int id, int usuarioID)
        {
            if(!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdministrativoApp.ExcluirUsuario(id,usuarioID, UsuarioLogado);

            if (!_processoAdministrativoApp.Entidade.EhValido)
                return AlertErro(_processoAdministrativoApp.Entidade.ObterMensagens());

            VisualizarProcessoAdministrativoViewModel viewModel;

            if (UsuarioLogado.UsuarioID == usuarioID)
            {
                viewModel = new VisualizarProcessoAdministrativoViewModel {RedirecionarIndex = true};
                EmiteMensagem(_processoAdministrativoApp.Entidade.ObterMensagens());
            }
            else
            {
                EmiteMensagem(_processoAdministrativoApp.Entidade.ObterMensagens(), true);
                viewModel = PrepararVisualizacao(_processoAdministrativoApp.Entidade.ProcessoAdministrativoID);
            }

            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaNiveisAcesso.cshtml", viewModel);
        }

    }
}