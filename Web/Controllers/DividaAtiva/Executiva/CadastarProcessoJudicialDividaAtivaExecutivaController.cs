using System.Linq;

namespace MVC.Controllers.DividaAtiva.Executiva
{
    using Application.ViewModel.Cadastro.Judicial;
    using Application.ViewModel.DividaAtiva.Executiva;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaExecutivaController
    {
        [HttpGet, PermissaoAcesso("CadastrarProcessoJudicial", controller)]
        public ActionResult CadastrarProcessoJudicial()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/DividaAtiva/Executiva/Fisico/SelecionarCDAs.cshtml", new SelecionarProcessoDividaCDAViewModel());
        }

        [HttpPost, PermissaoAcesso("CadastrarProcessoJudicial", controller)]
        public ActionResult SelecionarProcessos(SelecionarProcessoDividaCDAViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var vieModelCadastro = new CadastrarProcessosFisicosCobrancaExecutivaViewModel
            {
                Orgaos = _orgaoJulgadorApp.ObterSelectListAtivos(),
                DividaAtivaCDAs = viewModel.DividaAtivaCDAs
            };

            return View("~/Views/DividaAtiva/Executiva/Fisico/Cadastrar.cshtml", vieModelCadastro);
        }

        [HttpPost, PermissaoAcesso("CadastrarProcessoJudicial", controller)]
        public ActionResult CadastrarProcessoJudicial(CadastrarProcessosFisicosCobrancaExecutivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _cobrancaExecucaoFiscalApp.CadastrarProcessoJudicial(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Index");

            viewModel.Orgaos = _orgaoJulgadorApp.ObterSelectListAtivos();
            return View("~/Views/DividaAtiva/Executiva/Fisico/Cadastrar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("InserirOrgaoJulgador", controller)]
        public ActionResult InserirOrgaoJulgador(OrgaoJulgadorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _orgaoJulgadorApp.Inserir(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return null;
        }

        [PermissaoAcesso("CadastrarProcessoJudicial", controller)]
        public JsonResult ObterOrgaosJulgadoresSelec2()
        {
            return Json(_orgaoJulgadorApp.ObterSelect2Ativos(), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("CadastrarProcessoJudicial", controller)]
        public PartialViewResult ObterCDAs(string cpfCnpj)
        {
            var viewModel = _cobrancaExecucaoFiscalApp.ObterDividasComCDAGerada(cpfCnpj);
            return PartialView("~/Views/DividaAtiva/Executiva/Fisico/_ResultadoCDA.cshtml", new SelecionarProcessoDividaCDAViewModel { DividaAtivaCDAs = viewModel });
        }
    }
}