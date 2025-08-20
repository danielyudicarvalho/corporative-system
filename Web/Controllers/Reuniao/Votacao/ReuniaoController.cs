using Application.Interfaces.Modules.Reuniao.Pauta;
using Application.ViewModel.Relatorios;

namespace MVC.Controllers.Reuniao.Votacao
{
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Processo.Administrativo;
    using Application.Interfaces.Modules.Reuniao.Votacao;
    using Application.ViewModel.Reuniao.Votacao;
    using Application.ViewModel.Reuniao.Votacao.Visualizar;
    using Application.Interfaces.Modules.Reuniao.Incumbencia;
    using Application.Interfaces.Modules.Processo;
    using Architecture;
    using Domain.Logic.Entities;
    using System;
    using System.Web.Mvc;
    public partial class ReuniaoController : BaseController
    {
        private const string controller = "Reuniao";
        private readonly IReuniaoApplication _reuniaoApp;
        private readonly IConsultaReuniaoApplication _consultaApp;
        private readonly IProcessoAdministrativoApplication _processoAdmApp;
        private readonly IProcessoAdmDocumentoApplication _processoAdmDocumentoApp;
        private readonly IAreaApplication areaApp;
        private readonly IIncumbenciaReuniaoApplication incumbenciaReuniaoApp;
        private readonly IProcessoMotivoApplication processoMotivoApp;
        private readonly IReuniaoPautaApplication pautaApp;
        private readonly IConsultaReuniaoVotacaoItemApplication consultaReuniaoVotacaoItemApp;

        public ReuniaoController(IReuniaoApplication reuniaoApp, IConsultaReuniaoApplication consultaApp, IProcessoAdministrativoApplication processoAdmApp, IProcessoAdmDocumentoApplication processoAdmDocumentoApp, IAreaApplication areaApp, IIncumbenciaReuniaoApplication incumbenciaReuniaoApp, IProcessoMotivoApplication processoMotivoApp, IReuniaoPautaApplication pautaApp, IConsultaReuniaoVotacaoItemApplication consultaReuniaoVotacaoItemApp)
        {
            _reuniaoApp = reuniaoApp;
            _consultaApp = consultaApp;
            _processoAdmApp = processoAdmApp;
            _processoAdmDocumentoApp = processoAdmDocumentoApp;
            this.areaApp = areaApp;
            this.incumbenciaReuniaoApp = incumbenciaReuniaoApp;
            this.processoMotivoApp = processoMotivoApp;
            this.pautaApp = pautaApp;
            this.consultaReuniaoVotacaoItemApp = consultaReuniaoVotacaoItemApp;
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ObterParaVisualizar(id);

            if (viewModel.EhValido) return View("~/Views/Reuniao/Votacao/Visualizar/Visualizar.cshtml", ConfigurarViewModelVisualizar(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index", "Reuniao");
        }

        [PermissaoAcesso("VisualizarItens", controller)]
        public ActionResult VisualizarItens(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ObterParaVisualizar(id);
            viewModel.NaoExibirAsAcoes();

            if (viewModel.EhValido) return View("~/Views/Reuniao/Votacao/Visualizar/ItensDaReuniao/Visualizar.cshtml", ConfigurarViewModelVisualizar(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index", "Reuniao");
        }

        [PermissaoAcesso("VisualizarItens", controller)]
        public ActionResult RecarregarItens(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ObterParaVisualizar(id);
            viewModel.NaoExibirAsAcoes();

            if (viewModel.EhValido) return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Itens.cshtml", ConfigurarViewModelVisualizar(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index", "Reuniao");
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult ObterProcessosParaVisualizacaoPorItemPaiID(Guid id, int reuniaoItemPaiID, int ultimaOrdem, bool exibirAcoes = true)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ObterProcessosParaVisualizacaoPorItemPaiID(id, reuniaoItemPaiID, ultimaOrdem);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAutoInfracao"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Processo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
            viewModel.ExibirAcoes = exibirAcoes == true && viewModel.ExibirAcoes == true;
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Processos.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.Cancelar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }

        [HttpGet, PermissaoAcesso("Encerrar", controller)]
        public ActionResult Encerrar(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.Encerrar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }

        [HttpPost, PermissaoAcesso("PresidirReuniao", controller)]
        public ActionResult PresidirReuniao(Guid codigo, Guid codigoParticipante)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.PresidirReuniao(codigo, codigoParticipante, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Participantes.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }

        [HttpPost, PermissaoAcesso("ParticiparVotacao", controller)]
        public ActionResult ParticiparVotacao(Guid codigo, Guid codigoParticipante, bool participar)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ParticiparVotacao(codigo, codigoParticipante, participar, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Participantes.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }

        [PermissaoAcesso("EditarItem", controller)]
        public ActionResult CarregarModalEditarItemSubitem(Guid id, int reuniaoItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ObterParaEditarItemSubitem(id, reuniaoItemID);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Item/_FormItemSubitemModal.cshtml", viewModel);
        }

        [PermissaoAcesso("EditarItem", controller)]
        public ActionResult EditarItem(ItemReuniaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _reuniaoApp.EditarItem(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Itens.cshtml", ConfigurarViewModelVisualizar(_reuniaoApp.ObterParaVisualizar(viewModel.Codigo)));
        }

        [PermissaoAcesso("InserirItemSubitem", controller)]
        public JsonResult ObterProcessoPorNumeroProtocoloCpfNomeInteressadoSelect2Query(Select2Query param)
        {
            return Json(_processoAdmApp.ObterPorNumeroProtocoloCpfNomeInteressadoSelect2Query(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("InserirItemSubitem", controller)]
        public JsonResult ObterDocumentoPorIDDocOuTituloSelect2Query(Select2Query param)
        {
            return Json(_processoAdmDocumentoApp.ObterPorIDDocOuTituloSelect2Query(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("InserirItemSubitem", controller)]
        public ActionResult CarregarModalInserirItemSubitem(Guid id, int? reuniaoItemPaiID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ObterParaInserirItemSubitem(id, reuniaoItemPaiID);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Item/_FormItemSubitemModal.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("InserirItemSubitem", controller)]
        public ActionResult InserirItemSubitem(ItemReuniaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _reuniaoApp.InserirItemSubitem(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Itens.cshtml", ConfigurarViewModelVisualizar(_reuniaoApp.ObterParaVisualizar(viewModel.Codigo)));
        }

        [PermissaoAcesso("ImprimirListaPresenca", controller)]
        public ActionResult ImprimirListaPresenca(Guid codigo)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("GerarPdfListaPresenca", new {codigo })));
        }

        [PermissaoAcesso("ImprimirListaPresenca", controller)]
        public ActionResult GerarPdfListaPresenca(Guid codigo)
        {
            return new EmitirRelatorio(incumbenciaReuniaoApp.EmitirRelatorioListaPresenca(codigo));
        }

        private VisualizarReuniaoViewModel ConfigurarViewModelVisualizar(VisualizarReuniaoViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ReuniaoPauta"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAutoInfracao"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Processo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
            return viewModel;
        }
    }
}