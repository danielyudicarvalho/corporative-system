namespace MVC.Controllers.Cadastro.Pessoa.Fisica.Profissional
{
    using Application.ViewModel.Cadastro.ProfissionalSistema;
    using Application.ViewModel.Cadastro.ProfissionalSistema.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProfissionalSistemaController
    {
        [PermissaoAcesso("AnotacaoCurso", Controller)]
        public ActionResult AnotacaoCurso(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _profissionalSistemaApp.ObterParaInserirAnotacaoCurso(id);
            if (viewModel.EhValido) return View("~/Views/Cadastro/ProfissionalSistema/InserirAnotacaoCurso.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id, aba = EAbaVisualizarProfissionalSistema.AnotacaoCurso });
        }

        [HttpPost, PermissaoAcesso("AnotacaoCurso", Controller)]
        public ActionResult AnotacaoCurso(NovaAnotacaoCursoProfissionalSistemaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _profissionalSistemaApp.InserirAnotacaoCurso(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Cadastro/ProfissionalSistema/InserirAnotacaoCurso.cshtml", viewModel);

            return RedirectToAction("Visualizar", new { id = viewModel.ProfissionalSistemaID, aba = EAbaVisualizarProfissionalSistema.AnotacaoCurso });
        }

        [HttpPost, PermissaoAcesso("CancelarAnotacaoCurso", Controller)]
        public ActionResult CancelarAnotacaoCurso(int profissionalSistemaID, int profissionalSistemaAnotacaoCursoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _profissionalSistemaApp.CancelarAnotacaoCurso(profissionalSistemaID, profissionalSistemaAnotacaoCursoID, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            var viewModelVisualizar = CarregarVisualizarProfissional(profissionalSistemaID);
            viewModelVisualizar.AbaAtual = EAbaVisualizarProfissionalSistema.AnotacaoCurso;
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Visualizar/_Visualizar.cshtml", viewModelVisualizar);
        }
    }
}