namespace MVC.Controllers.Fiscalizacao.Auto
{
    using Domain.Logic.Entities;
    using Application.ViewModel.Fiscalizacao.Auto;
    using Architecture;
    using System.Web.Mvc;

    public partial class AutoInfracaoController
    {
        [HttpPost]
        [PermissaoAcesso("ComplementarDefesa", controller)]
        public ActionResult ComplementarDefesa(ComplementarDefesaInstrucaoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");


            viewModel = _autoInfracaoApp.ComplementarDefesa(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);

            var viewModelVisualizar = _autoInfracaoApp.ObterPorID(viewModel.AutoInfracaoID);
            viewModelVisualizar.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Fiscalizacao/Auto/Visualizar/_AbaDefesa.cshtml", viewModelVisualizar);
        }

        [HttpGet]
        [PermissaoAcesso("CancelarComplementacaoDefesa", controller)]
        public ActionResult CancelarComplementacaoDefesa(int id, int autoInfracaoComplementacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _autoInfracaoApp.CancelarComplementacao(id, autoInfracaoComplementacaoID, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Fiscalizacao/Auto/Visualizar/_AbaDefesa.cshtml", viewModel);
        }


        [HttpPost]
        [PermissaoAcesso("ComplementarInstrucao", controller)]
        public ActionResult ComplementarInstrucao(ComplementarDefesaInstrucaoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");


            viewModel = _autoInfracaoApp.ComplementarInstrucao(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);

            var viewModelVisualizar = _autoInfracaoApp.ObterPorID(viewModel.AutoInfracaoID);
            viewModelVisualizar.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Fiscalizacao/Auto/Visualizar/_AbaInstrucao.cshtml", viewModelVisualizar);
        }

        [HttpGet]
        [PermissaoAcesso("CancelarComplementacaoInstrucao", controller)]
        public ActionResult CancelarComplementacaoInstrucao(int id, int autoInfracaoComplementacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _autoInfracaoApp.CancelarComplementacao(id, autoInfracaoComplementacaoID, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Fiscalizacao/Auto/Visualizar/_AbaInstrucao.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult Select2QueryProfissionalSistema(Select2Query param)
        {
            return Json(profissionalSistemaApp.Select2QueryProfissionaisSistema(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult Select2QueryEmpresaSistema(Select2Query param)
        {
            return Json(empresaSistemaApp.ObterPorNomeOuCnpjOuNumeroRegistroOuNumeroVistoSelect2(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult Select2QueryArt(Select2Query param)
        {
            return Json(artApp.ObterPorNumeroOuNomeOuCpfProfissionalSelect2(param), JsonRequestBehavior.AllowGet);
        }
    }
}