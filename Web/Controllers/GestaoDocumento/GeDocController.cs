namespace MVC.Controllers.GestaoDocumento
{
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Administracao.Servico;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.GestaoDocumento;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Web.Mvc;

    public partial class GeDocController : BaseController
    {
        private const string controller = "GeDoc";
        private readonly IGeDocApplication _geDocApp;
        private readonly IAreaApplication _areaApp;
        private readonly IServicoApplication _servicoApp;
        private readonly IConsultaGeDocApplication _consultaApp;
        private readonly IGrupoAcessoPerfilApplication _grupoAcessoPerfilApp;
        private readonly IGeDocPalavraChaveApplication _palavraChaveApp;

        public GeDocController(IGeDocApplication geDocApp, IAreaApplication areaApp, IServicoApplication servicoApp, IConsultaGeDocApplication consultaApp, IGrupoAcessoPerfilApplication grupoAcessoPerfilApp,
            IGeDocPalavraChaveApplication palavraChaveApp)
        {
            _geDocApp = geDocApp;
            _areaApp = areaApp;
            _servicoApp = servicoApp;
            _consultaApp = consultaApp;
            _grupoAcessoPerfilApp = grupoAcessoPerfilApp;
            _palavraChaveApp = palavraChaveApp;
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult MenuAssistentePassos(Guid codigo, EPassoGeDoc passo)
        {
            var viewModel = _geDocApp.ObterPassosParaMenu(codigo);
            viewModel.PassoAtual = passo;
            viewModel.Codigo = codigo;
            return PartialView("~/Views/GestaoDocumento/Novo/Passo/_MenuPassos.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Visualizar(Guid id)
        {
            var viewModel = _geDocApp.ObterParaVisualizar(id);
            if (viewModel == null) return RedirectToAction("Index");

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/GestaoDocumento/Visualizar/Visualizar.cshtml", viewModel);
        }
    }
}