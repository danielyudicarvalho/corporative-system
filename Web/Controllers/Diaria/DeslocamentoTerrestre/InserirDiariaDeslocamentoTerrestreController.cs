namespace MVC.Controllers.Diaria.DeslocamentoTerrestre
{
    using Application.ViewModel.Diaria.DeslocamentoTerrestre;
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DiariaDeslocamentoTerrestreController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/DeslocamentoTerrestre/Inserir.cshtml", ConfigurarParaInserir(new InserirDiariaDeslocamentoTerrestreViewModel()));
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(InserirDiariaDeslocamentoTerrestreViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _deslocamentoTerrestreApp.Inserir(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Diaria/DeslocamentoTerrestre/Inserir.cshtml", ConfigurarParaInserir(viewModel));

            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterMunicipiosPorUF(EUF uf)
        {
            return Json(_municipioApp.ObterPorUFSelect2(uf), JsonRequestBehavior.AllowGet);
        }

        private InserirDiariaDeslocamentoTerrestreViewModel ConfigurarParaInserir(InserirDiariaDeslocamentoTerrestreViewModel viewModel)
        {
            viewModel.MunicipiosOrigem = _municipioApp.ObterPorUF(viewModel.UFOrigemID ?? 0).ToList();
            viewModel.MunicipiosDestino = _municipioApp.ObterPorUF(viewModel.UFDestinoID ?? 0).ToList();
            return viewModel;
        }
    }
}