namespace MVC.Controllers.Processo.Administrativo.Postagem
{
    using Application.ViewModel.Processo.Administrativo.Postagem.Vincular;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcessoAdmPostagemController
    {
        [PermissaoAcesso("VincularControlePostagem", controller)]
        public ActionResult VincularControlePostagem()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new VincularControlePostagemPesquisaViewModel
            {
                Servicos = _servicoApp.ObterServicosNoProcessoAdministrativo(),
                AreasAtuais = _areaApp.ObterAreasAtuaisNoProcessoAdministrativo()
            };

            return View("~/Views/Processo/Administrativo/Postagem/Vincular/VincularControlePostagem.cshtml",viewModel);
        }

        [HttpPost, PermissaoAcesso("VincularControlePostagem", controller)]
        public ActionResult ConsultaProcessoVincularControlePostagemPaginacao(VincularControlePostagemPesquisaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = Cosulta(viewModel);
            return PartialView("~/Views/Processo/Administrativo/Postagem/Vincular/_ResultadoPesquisa.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("VincularControlePostagem", controller)]
        public ActionResult VincularControlePostagem(int id, VincularControlePostagemPesquisaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAdmPostagemApp.VincularControlePostagem(viewModel, id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            viewModel = Cosulta(viewModel);
            return PartialView("~/Views/Processo/Administrativo/Postagem/Vincular/_ResultadoPesquisa.cshtml", viewModel);
        }

        private VincularControlePostagemPesquisaViewModel Cosulta(VincularControlePostagemPesquisaViewModel viewModel)
        {
            viewModel = _consultaProcessoAdmVincularPostagemApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.UsuarioLogado = UsuarioLogado;
            return viewModel;
        }
    }
}