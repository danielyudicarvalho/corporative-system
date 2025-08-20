namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.Cadastro.Pessoa;
    using Application.ViewModel.DividaAtiva.Administrativa;
    using Architecture;
    using Domain.Logic.Entities;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo1(int? id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!id.HasValue) return View("~/Views/DividaAtiva/Administrativa/Passo1/DadosCadastrais.cshtml", new DividaAtivaFisicaPasso1ViewModel());

            var viewModel = _dividaAtivaAdmFisicaApp.ObterParaAlterarPasso1(id.Value);
            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/DividaAtiva/Administrativa/Passo1/AlterarDadosCadastrais.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo1(DividaAtivaFisicaPasso1ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _dividaAtivaAdmFisicaApp.Nova(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Passo2", new { id = viewModel.DividaAtivaID });

            viewModel.Interessados = new List<PessoaViewModel> { _pessoaApp.ObterPorID(viewModel.PessoaID ?? 0) };
            return View("~/Views/DividaAtiva/Administrativa/Passo1/DadosCadastrais.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AlterarPasso1(DividaAtivaFisicaPasso1ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _dividaAtivaAdmFisicaApp.Alterar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Passo2", new { id = viewModel.DividaAtivaID });

            return View("~/Views/DividaAtiva/Administrativa/Passo1/AlterarDadosCadastrais.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterPessoasSelect2Query(Select2Query param)
        {
            return Json(_pessoaApp.ObterPessoasPorNomeCpfCnpjSelect2(param), JsonRequestBehavior.AllowGet);
        }
    }
}