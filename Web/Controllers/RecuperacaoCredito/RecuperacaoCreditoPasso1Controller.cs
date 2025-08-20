namespace MVC.Controllers.RecuperacaoCredito
{
    using Architecture;
    using Domain.Logic.Entities;
    using Application.ViewModel.RecuperacaoCredito.Passo1;
    using System.Web.Mvc;
    public partial class RecuperacaoCreditoController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo1()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _recuperacaoCreditoApp.VerificaSePossuiCalendarioVigente();

            if (!_recuperacaoCreditoApp.Entidade.EhValido)
            {
                EmiteMensagem(_recuperacaoCreditoApp.Entidade.ObterMensagens());
                return RedirectToAction("Index");
            }

            return View("~/Views/RecuperacaoCredito/Passo1/Passo1.cshtml", new RecuperacaoCreditoPasso1ViewModel());
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo1(RecuperacaoCreditoPasso1ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _recuperacaoCreditoApp.VerificaSePossuiCalendarioVigente();

            if (!_recuperacaoCreditoApp.Entidade.EhValido)
            {
                EmiteMensagem(_recuperacaoCreditoApp.Entidade.ObterMensagens());
                return RedirectToAction("Index");
            }

            viewModel = _recuperacaoCreditoApp.SalvarDadosPasso1(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if(viewModel.EhValido) return RedirectToAction("Passo2", new { id = viewModel.RecuperacaoCreditoID });
          
            viewModel = ConfigurarRetornoPorQuebraDeRegra(viewModel);

            return View("~/Views/RecuperacaoCredito/Passo1/Passo1.cshtml", viewModel);
        }

        private RecuperacaoCreditoPasso1ViewModel ConfigurarRetornoPorQuebraDeRegra(RecuperacaoCreditoPasso1ViewModel viewModel)
        {
            var viewModelRetorno = _recuperacaoCreditoApp.ObterEValidarDevedorESuasDividas(viewModel.PessoaID ?? 0);
            viewModelRetorno.Devedores = _pessoaApp.ObterPessoaPorIDSelectList(viewModel.PessoaID ?? 0);
            viewModelRetorno.TipoDividaRecuperacaoCreditoValorID = viewModel.TipoDividaRecuperacaoCreditoValorID;
            viewModelRetorno.AnuidadeID = viewModel.AnuidadeID;
            return viewModelRetorno;
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterPessoasSelect2Query(Select2Query param)
        {
            return Json(_pessoaApp.ObterPessoasPorNomeCpfCnpjSelect2(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public PartialViewResult ObterDevedor(int pessoaID)
        {
            var viewModel = _recuperacaoCreditoApp.ObterEValidarDevedorESuasDividas(pessoaID);

            if (!viewModel.EhValido)
                EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/RecuperacaoCredito/Passo1/_Dividas.cshtml", viewModel);
        }
    }
}