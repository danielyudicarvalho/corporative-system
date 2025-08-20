namespace MVC.Controllers.Ouvidoria
{
    using Application.ViewModel.Ouvidoria.Manifesto.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class ManifestoController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Ouvidoria/Manifesto/Manutencao/Index.cshtml", new ConsultaManifestoViewModel
            {
                Assuntos = servicoManifestoBusiness.ObterAssuntosServicosCadastradosNoManifesto(),
                UsuarioLogado = UsuarioLogado,
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaManifestoPaginacao(ConsultaManifestoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Ouvidoria/Manifesto/Manutencao/_ResultadoPesquisaMnt.cshtml", Consulta(viewModel));
        }

        [PermissaoAcesso("IndexInteressado", controller)]
        public ActionResult IndexInteressado()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Ouvidoria/Manifesto/Manutencao/Interessado/Index.cshtml", new ConsultaManifestoViewModel
            {
                Assuntos = servicoManifestoBusiness.ObterAssuntosServicosCadastradosNoManifestoPorInteressado(UsuarioLogado),
                UsuarioLogado = UsuarioLogado,
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            });
        }

        [HttpPost, PermissaoAcesso("IndexInteressado", controller)]
        public ActionResult ConsultaManifestoInteressadoPaginacao(ConsultaManifestoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Ouvidoria/Manifesto/Manutencao/Interessado/_ResultadoPesquisaMnt.cshtml", ConsultaInteressado(viewModel));
        }

        private ConsultaManifestoViewModel Consulta(ConsultaManifestoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaManifestoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
        private ConsultaManifestoViewModel ConsultaInteressado(ConsultaManifestoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaManifestoInteressadoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}