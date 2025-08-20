namespace MVC.Controllers.Cadastro.Postagem
{
    using System;
    using System.Collections.Generic;
    using Business.Logic.Fiscalizacao.Auto;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Relatorios.Fiscalizacao;
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Cadastro.Postagem;
    using Application.ViewModel.Cadastro.Postagem;
    using Architecture;
    using System.Web.Mvc;
    using Application.ViewModel.Relatorios;
    public class RelatorioPostagemController : BaseController
    {
        private const string controller = "RelatorioPostagem";
        private readonly IConsultaRelatorioPostagemApplication _consultaApp;
        private readonly IAreaApplication _areaApp;

        public RelatorioPostagemController(IConsultaRelatorioPostagemApplication consultaApp, IAreaApplication areaApp)
        {
            _consultaApp = consultaApp;
            _areaApp = areaApp;
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index(EConsultaRelatorioPostagemOrigem? origemID)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaRelatorioPostagemViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Areas = _areaApp.ObterAreasVinculadasARelatorioDePostagemNoProcessoAdm(),
                Origem = origemID
            };

            return View("~/Views/Cadastro/Postagem/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult Filtrar(ConsultaRelatorioPostagemViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Cadastro/Postagem/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("ImprimirRelatorio", controller)]
        public ActionResult ImprimirRelatorio(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfRelatorio", new { id })));
        }

        [PermissaoAcesso("ImprimirRelatorio", controller)]
        public ActionResult ImprimirPdfRelatorio(int id)
        {
            return new EmitirRelatorio(_consultaApp.EmitirRelatorio(id));
        }

        [PermissaoAcesso("ImprimirRelatorioAR", controller)]
        public ActionResult ImprimirRelatorioAR(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfRelatorioAR", new { id })));
        }

        [PermissaoAcesso("ImprimirRelatorioAR", controller)]
        public ActionResult ImprimirPdfRelatorioAR(int id)
        {
            return new EmitirRelatorio(_consultaApp.EmitirRelatorioAR(id, WebConfig.EnderecoDaAplicacao));
        }


        [PermissaoAcesso("ImprimirAutos", controller)]
        public ActionResult ImprimirAutos(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfAutos", new { id })));
        }

        [PermissaoAcesso("ImprimirAutos", controller)]
        public ActionResult ImprimirPdfAutos(int id)
        {
            var anexos = new List<DocumentoPdf>();
            var business = new AutoInfracaoBusiness {EntidadeRelatorio = new AutoInfracaoRelatorio {ID = 0,BloquearCPF = true}};
            foreach (var autoID in _consultaApp.ObterAutosIDs(id))
            {
                business.EntidadeRelatorio.ID = autoID;
                anexos.Add(new DocumentoPdf
                {
                    Arquivo = new EmitirRelatorio(business.EmitirRelatorio()).ObtemRelatorioBinario(),
                    TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF, Data = DateTime.Now
                });
            }

            return File(PdfHelper.MergePdfsSemNumeroDePaginas(anexos), "application/pdf");
        }
    }
}