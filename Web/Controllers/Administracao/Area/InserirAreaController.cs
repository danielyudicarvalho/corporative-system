namespace MVC.Controllers.Administracao
{
    using Application.ViewModel.Administracao.Area;
    using Architecture;
    using System.Web.Mvc;

    public partial class AreaController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Ramais = null;
            var viewModel = new EditarOuInserirAreaViewModel();
            return View("~/Views/Administracao/Area/Inserir.cshtml", ConfigurarViewModel(viewModel));
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(EditarOuInserirAreaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Ramais = Ramais;
            viewModel = areaApp.Inserir(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return View("~/Views/Administracao/Area/Inserir.cshtml", ConfigurarViewModel(viewModel));

            Ramais = null;
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult InserirRamalNovaArea(InserirAreaRamalViewModel viewModel)
        {
            return InserirRamal(viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult RemoverRamalNovaArea(int ramal)
        {
            return RemoverRamal(ramal);
        }
    }
}