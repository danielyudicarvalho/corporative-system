namespace MVC.Controllers.Cadastro.Pessoa.Fisica.Profissional
{
    using Application.ViewModel.Cadastro.ProfissionalSistema.Manutencao;
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Web.Mvc;

    public partial class ProfissionalSistemaController
    {
        [PermissaoAcesso("Index", Controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/ProfissionalSistema/Manutencao/Index.cshtml", new ConsultaProfissionalSistemaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller) });
        }

        [HttpPost, PermissaoAcesso("Index", Controller)]
        [LogAcesso]
        public ActionResult PesquisaProfissional(ConsultaProfissionalSistemaViewModel viewModel)
        {
            return Consulta(viewModel);
        }

        [PermissaoAcesso("Index", Controller)]
        public JsonResult ObterMunicipiosPorUF(EUF uf)
        {
            return Json(_municipioApp.ObterPorUFSelect2(uf), JsonRequestBehavior.AllowGet);
        }

        private ActionResult Consulta(ConsultaProfissionalSistemaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaProfissionalSistemaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Manutencao/_ResultadoPesquisa.cshtml", viewModel);
        }
    }
}