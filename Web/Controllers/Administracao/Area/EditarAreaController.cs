namespace MVC.Controllers.Administracao
{
    using Application.ViewModel.Administracao.Area;
    using Architecture;
    using System.Web.Mvc;

    public partial class AreaController
    {
        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = areaApp.ObterParaEditar(id);
            if (viewModel.EhValido)
            {
                viewModel.EhEdicao = true;
                viewModel = ConfigurarViewModel(viewModel);
                Ramais = viewModel.Ramais;
                return View("~/Views/Administracao/Area/Editar.cshtml", viewModel);
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(EditarOuInserirAreaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Ramais = Ramais;
            viewModel.EhEdicao = true;
            viewModel = areaApp.Editar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return View("~/Views/Administracao/Area/Editar.cshtml", ConfigurarViewModel(viewModel));

            Ramais = null;
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult InserirRamalEditarArea(InserirAreaRamalViewModel viewModel)
        {
            viewModel.EhEdicaoArea = true;
            return InserirRamal(viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult RemoverRamalEditarArea(int ramal)
        {
            return RemoverRamal(ramal);
        }
    }
}