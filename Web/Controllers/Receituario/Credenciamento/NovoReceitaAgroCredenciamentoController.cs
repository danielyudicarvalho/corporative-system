namespace MVC.Controllers.Receituario.Credenciamento
{
    using Application.ViewModel.Receituario.Credencimamento;
    using Architecture;
    using Domain.Logic.Entities;
    using System.Web.Mvc;

    public partial class ReceitaAgroCredenciamentoController
    {
        [PermissaoAcesso("Novo", controller)]
        public ActionResult Novo()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Receituario/Credenciamento/Novo.cshtml", new NovoCredenciamentoReceitaAgroViewModel());
        }

        [HttpPost]
        [PermissaoAcesso("Novo", controller)]
        public ActionResult Novo(NovoCredenciamentoReceitaAgroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _receitaAgroCredenciamentoApp.Novo(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Receituario/Credenciamento/Novo.cshtml", viewModel);
        }

        [PermissaoAcesso("Novo", controller)]
        public JsonResult ObterPessoasSelect2Query(Select2Query param)
        {
            return Json(pessoaApp.ObterPessoasPorNomeCpfCnpjSelect2(param), JsonRequestBehavior.AllowGet);
        }
    }
}