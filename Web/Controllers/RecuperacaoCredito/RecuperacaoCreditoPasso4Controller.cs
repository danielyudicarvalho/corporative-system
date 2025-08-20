namespace MVC.Controllers.RecuperacaoCredito
{
    using Application.ViewModel.RecuperacaoCredito.Passo4;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities;
    using System.Web.Mvc;

    public partial class RecuperacaoCreditoController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo4(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _recuperacaoCreditoApp.ObterParaInformarAssinadores(id);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            ConfigurarUsuariosPasso4(ref viewModel);
            return View("~/Views/RecuperacaoCredito/Passo4/Passo4.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo4(RecuperacaoCreditoPasso4ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _recuperacaoCreditoApp.SalvarDadosPasso4(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Passo5", new { id = viewModel.RecuperacaoCreditoID });

            ConfigurarUsuariosPasso4(ref viewModel);
            return View("~/Views/RecuperacaoCredito/Passo4/Passo4.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterUsuariosPorNomeCpfEmailSelect2(Select2Query param)
        {
            return Json(_usuarioApp.ObterUsuariosAtivosPorNomeCpfEmailSelect2(param), JsonRequestBehavior.AllowGet);
        }

        private void ConfigurarUsuariosPasso4(ref RecuperacaoCreditoPasso4ViewModel viewModel)
        {
            viewModel.SelectListUsuariosColaboradores = _usuarioApp.ObterUsuariosColaboradoresAtivos();

            if (viewModel.CpfCnpj.ValidarCnpj())
                viewModel.SelectListUsuariosEmpresa = _usuarioApp.ObterUsuariosAtivosDaEmpresaGrupoAcessoSelectList(viewModel.PessoaID);
        }
    }
}