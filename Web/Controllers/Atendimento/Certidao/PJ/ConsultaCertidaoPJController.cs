namespace MVC.Controllers.Atendimento.Certidao.PJ
{
    using Application.ViewModel.Atendimento.Certidao.PJ;
    using Architecture;
    using Commons.Util;
    using System.Web.Mvc;

    public partial class CertidaoPJController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var vm = new ConsultaCertidaoPJViewModel();
            if (!UsuarioLogado.EhFuncionarioDoCrea)
            {
                vm = _empresaSistemaApp.ObterEmpresaParaConsultaCertidao(UsuarioLogado.PessoaJuridicaID ?? 0);
                if (vm == null)
                {
                    AdicionarMensagem("A manutenção de certidão de pessoa jurídica só é permitida para empresas do sistema!", ETipoMensagem.AVISO);
                    EmiteMensagem();
                    return RedirectToAction("Index", "Home");
                }
            }

            vm.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/Atendimento/Certidao/PJ/Index.cshtml", vm);
        }

        [PermissaoAcesso("Index", controller), HttpPost]
        public ActionResult PesquisarCertidao(ConsultaCertidaoPJViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            vm.UsuarioLogado = UsuarioLogado;
            vm = _consultaCertidaoApp.ConsultarPaginacao(vm, UsuarioLogado);
            vm.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Atendimento/Certidao/PJ/_ResultadoPesquisaMnt.cshtml", vm);
        }
    }
}