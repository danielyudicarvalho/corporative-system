namespace MVC.Controllers.Atendimento.Certidao.PJ
{
    using Application.Interfaces.Modules.Atendimento.Certidao.PJ;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.ViewModel.Atendimento.Certidao.PJ;
    using Architecture;
    using System.Web.Mvc;

    public partial class CertidaoPJController : BaseController
    {
        private readonly ICertidaoPessoaJuridicaApplication _certidaoApp;
        private readonly IConsultaCertidaoPessoaJuridicaApplication _consultaCertidaoApp;
        private readonly IEmpresaSistemaApplication _empresaSistemaApp;
        private const string controller = "CertidaoPJ";

        public CertidaoPJController(ICertidaoPessoaJuridicaApplication certidaoApp, IConsultaCertidaoPessoaJuridicaApplication consultaCertidaoApp, IEmpresaSistemaApplication empresaSistemaApp)
        {
            _certidaoApp = certidaoApp;
            _consultaCertidaoApp = consultaCertidaoApp;
            _empresaSistemaApp = empresaSistemaApp;
        }

        [HttpGet, PermissaoAcesso("Nova", controller)]
        public ActionResult Nova()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new NovaCertidaoPJViewModel();
            if (UsuarioLogado.EhFuncionarioDoCrea) return View("~/Views/Atendimento/Certidao/PJ/Nova.cshtml", viewModel);
            viewModel = _certidaoApp.ObterSolicitantePorID(UsuarioLogado.PessoaJuridicaID ?? 0);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }

            viewModel.EhEmpresa = true;
            return View("~/Views/Atendimento/Certidao/PJ/Nova.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Nova", controller)]
        public ActionResult Nova(NovaCertidaoPJViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _certidaoApp.Nova(viewModel, UsuarioLogado);
            EmiteMensagem(_certidaoApp.Entidade.ObterMensagens());
            if (_certidaoApp.Entidade.EhValido)
            {
                TempData["NumeroCertidaoPessoaJuridica"] = _certidaoApp.Entidade.Numero;
                TempData["TipoCertidaoPJ"] = (int)viewModel.TipoCertidaoPJValorID.Value;
                return RedirectToAction("Index");
            }

            viewModel = _certidaoApp.ObterSolicitantePorID(viewModel.PessoaID ?? 0);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }

            viewModel.EhEmpresa = !UsuarioLogado.EhFuncionarioDoCrea;
            return View("~/Views/Atendimento/Certidao/PJ/Nova.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Nova", controller)]
        public ActionResult PesquisarSolicitante(NovaCertidaoPJViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _certidaoApp.ObterSolicitantePorCnpj(viewModel.Cnpj);
            viewModel.EhEmpresa = !UsuarioLogado.EhFuncionarioDoCrea;
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Atendimento/Certidao/PJ/_ResultadoSolicitante.cshtml", viewModel);
        }
    }
}