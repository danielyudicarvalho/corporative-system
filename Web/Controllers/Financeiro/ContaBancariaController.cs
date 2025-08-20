namespace MVC.Controllers.Financeiro
{
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Financeiro;
    using Application.ViewModel.Financeiro.ContaBancaria;
    using Application.ViewModel.Financeiro.Pix;
    using Architecture;
    using Domain.Logic.Entities;
    using System.Web.Mvc;

    public class ContaBancariaController : BaseController
    {
        private const string controller = "ContaBancaria";
        private readonly IPessoaApplication _pessoaApp;
        private readonly IBancoApplication _bancoApp;

        public ContaBancariaController(IPessoaApplication pessoaApp, IBancoApplication bancoApp)
        {
            _pessoaApp = pessoaApp;
            _bancoApp = bancoApp;
        }

        [PermissaoAcesso("ContasBancarias", controller)]
        public ActionResult ContasBancarias(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _pessoaApp.ObterContasBancariasPorPessoa(id);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return RedirectToAction("Index", "Home");

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/Financeiro/ContaBancaria/ContasBancarias.cshtml", viewModel);
        }

        [PermissaoAcesso("ContasBancarias", controller)]
        public JsonResult Select2QueryBanco(Select2Query param)
        {
            return Json(_bancoApp.ObterBancosAtivosSelect2Query(param), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("ContasBancarias", controller)]
        public ActionResult Inserir(NovaContaBancariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelRetorno = _pessoaApp.AdicionarContaBancaria(viewModel, UsuarioLogado);
            if (!viewModelRetorno.EhValido) return AlertErro(viewModelRetorno.ObterMensagens());

            EmiteMensagem(viewModelRetorno.ObterMensagens());
            viewModelRetorno.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Financeiro/ContaBancaria/_Contas.cshtml", viewModelRetorno);
        }

        [HttpPost, PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, int contaBancariaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _pessoaApp.CancelarContaBancaria(id, contaBancariaID, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Financeiro/ContaBancaria/_Contas.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("ContasBancarias", controller)]
        public ActionResult AdicionarChavePix(NovaChavePixViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelRetorno = _pessoaApp.AdicionarChavePix(viewModel, UsuarioLogado);
            if (!viewModelRetorno.EhValido) return AlertErro(viewModelRetorno.ObterMensagens());

            EmiteMensagem(viewModelRetorno.ObterMensagens());
            viewModelRetorno.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Financeiro/ContaBancaria/_Chaves.cshtml", viewModelRetorno);
        }

        [HttpPost, PermissaoAcesso("Cancelar", controller)]
        public ActionResult CancelarChavePix(NovaChavePixViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelRetorno = _pessoaApp.CancelarChavePix(viewModel.PessoaID, viewModel.Chave, UsuarioLogado);
            EmiteMensagem(viewModelRetorno.ObterMensagens());
            viewModelRetorno.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Financeiro/ContaBancaria/_Chaves.cshtml", viewModelRetorno);
        }
    }
}