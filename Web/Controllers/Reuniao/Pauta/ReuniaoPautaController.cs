namespace MVC.Controllers.Reuniao.Pauta
{
    using Application.Interfaces.Modules.Atendimento.Processo;
    using Application.Interfaces.Modules.Processo.Administrativo;
    using Application.Interfaces.Modules.Reuniao.Pauta;
    using Application.Interfaces.Modules.Reuniao.Votacao;
    using Application.ViewModel.Relatorios;
    using Application.ViewModel.Reuniao.Pauta.Inserir;
    using Application.ViewModel.Reuniao.Pauta.Visualizar;
    using Architecture;
    using Domain.Logic.Entities;
    using System.Net;
    using System.Web.Mvc;

    public class ReuniaoPautaController : BaseController
    {
        private const string controller = "ReuniaoPauta";
        private readonly IReuniaoPautaApplication pautaApp;
        private readonly IProcessoAdministrativoApplication processoAdmApp;
        private readonly IProcessoAdmDocumentoApplication processoAdmDocumentoApp;
        private readonly IReuniaoApplication reuniaoApp;
        private readonly IProcessoAtendimentoApplication processoAtendimentoApp;

        public ReuniaoPautaController(IReuniaoPautaApplication pautaApp, IProcessoAdministrativoApplication processoAdmApp, IProcessoAdmDocumentoApplication processoAdmDocumentoApp, IReuniaoApplication reuniaoApp, IProcessoAtendimentoApplication processoAtendimentoApp)
        {
            this.pautaApp = pautaApp;
            this.processoAdmApp = processoAdmApp;
            this.processoAdmDocumentoApp = processoAdmDocumentoApp;
            this.reuniaoApp = reuniaoApp;
            this.processoAtendimentoApp = processoAtendimentoApp;
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = pautaApp.ObterParaVisualizarPauta(id);

            if (viewModel?.AgendaReuniaoID == 0) return RedirectToAction("Index", "AgendaReuniao");

            return View("~/Views/Reuniao/Pauta/Visualizar/Visualizar.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }

        [HttpGet, PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = pautaApp.Cancelar(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = pautaApp.Inserir(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Visualizar", "AgendaReuniao", new { id });

            return RedirectToAction("Visualizar", new { id = viewModel.ReuniaoPautaID });
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult InserirItem(InserirPautaItemViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = pautaApp.InserirItem(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_ItensAtivos.cshtml", ConfigurarViewModelVisualizar(pautaApp.ObterParaVisualizarPauta(viewModel.ReuniaoPautaID)));
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarViewModelEditarItemModal(int id, int reuniaoPautaItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = pautaApp.ObterItemParaEditar(id, reuniaoPautaItemID);
            if (viewModel.EhValido)
            {
                //if (viewModel.ProcessoAdmDocumentoID.HasValue)
                //{
                //    var documento = processoAdmDocumentoApp.ObterPorID(viewModel.ProcessoAdmDocumentoID.Value);
                //    viewModel.DocumentosProcessoAdm.Add(new SelectListItem { Text = documento.IdentificacaoVisualizacao, Value = documento.ProcessoAdmDocumentoID.ToString() });
                //}

                //if (viewModel.ProcessoAdministrativoID.HasValue)
                //    viewModel.ProcessosAdm = processoAdmApp.ObterPorIDSelectList(viewModel.ProcessoAdministrativoID.Value).ToList();

                //if (viewModel.ProcessoAtendimentoID.HasValue)
                //    viewModel.ProcessosAtendimento = processoAtendimentoApp.ObterPorIDSelectList(viewModel.ProcessoAtendimentoID.Value).ToList();

                viewModel.Resumo = WebUtility.HtmlDecode(viewModel.Resumo);
                return PartialView("~/Views/Reuniao/Pauta/Visualizar/_FormItemModal.cshtml", viewModel);
            }

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_FormItemModal.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult EditarItem(InserirPautaItemViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = pautaApp.EditarItem(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_ItensAtivos.cshtml", ConfigurarViewModelVisualizar(pautaApp.ObterParaVisualizarPauta(viewModel.ReuniaoPautaID)));
        }

        [HttpGet, PermissaoAcesso("Inserir", controller)]
        public ActionResult CancelarItem(int id, int reuniaoPautaItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = pautaApp.CancelarItem(id, reuniaoPautaItemID, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_ItensAtivos.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult InserirItensProcessoAI(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = pautaApp.InserirItensProcessoAI(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_ItensAtivos.cshtml", ConfigurarViewModelVisualizar(pautaApp.ObterParaVisualizarPauta(viewModel.ReuniaoPautaID)));
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult InserirItensProcessoAtendimento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = pautaApp.InserirItensProcessoAtendimento(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_ItensAtivos.cshtml", ConfigurarViewModelVisualizar(pautaApp.ObterParaVisualizarPauta(viewModel.ReuniaoPautaID)));
        }

        [PermissaoAcesso("ReordenarItemOuSubItem", controller)]
        public ActionResult MoverItemOuSubItemParaCima(int reuniaoPautaID, int reuniaoPautaItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = pautaApp.MoverItemOuSubItemParaCima(reuniaoPautaID, reuniaoPautaItemID, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_ItensAtivos.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }

        [PermissaoAcesso("ReordenarItemOuSubItem", controller)]
        public ActionResult MoverItemOuSubItemParaBaixo(int reuniaoPautaID, int reuniaoPautaItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = pautaApp.MoverItemOuSubItemParaBaixo(reuniaoPautaID, reuniaoPautaItemID, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_ItensAtivos.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }


        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterProcessoAtendimentoPorNumeroProtocoloCpfNomeSelect2Query(Select2Query param)
        {
            return Json(processoAtendimentoApp.ObterProcessosPorNumeroProtocoloCpfNome(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterProcessoPorNumeroProtocoloCpfNomeInteressadoSelect2Query(Select2Query param)
        {
            return Json(processoAdmApp.ObterPorNumeroProtocoloCpfNomeInteressadoSelect2Query(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterDocumentoPorIDDocOuTituloSelect2Query(Select2Query param)
        {
            return Json(processoAdmDocumentoApp.ObterPorIDDocOuTituloSelect2Query(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult ObterProcessosParaVisualizacaoPorPautaItemPaiID(int reuniaoPautaID, int reuniaoPautaItemPaiID, int ultimaOrdem)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = pautaApp.ObterProcessosParaVisualizacaoPorPautaItemPaiID(reuniaoPautaID, reuniaoPautaItemPaiID, ultimaOrdem);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAutoInfracao"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Processo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
            return PartialView("~/Views/Reuniao/Pauta/Visualizar/_Processos.cshtml", viewModel);
        }

        [PermissaoAcesso("ImprimirPauta", controller)]
        public ActionResult Imprimir(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPauta", new { id })));
        }

        [PermissaoAcesso("ImprimirPauta", controller)]
        public ActionResult ImprimirPauta(int id)
        {
            return pautaApp.ExisteRelatorio(id) ? new EmitirRelatorio(pautaApp.EmitirRelatorio(id)) : null;
        }


        [PermissaoAcesso("ImprimirConvocacao", controller)]
        public ActionResult ImprimirConvocacao(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirRelatorioConvocacao", new { id })));
        }

        [PermissaoAcesso("ImprimirConvocacao", controller)]
        public ActionResult ImprimirRelatorioConvocacao(int id)
        {

            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            return new EmitirRelatorio(reuniaoApp.EmitirRelatorioConvocacao(id,UsuarioLogado));
        }




        [PermissaoAcesso("IniciarReuniao", controller)]
        public ActionResult IniciarReuniao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            reuniaoApp.IniciarReuniao(id, UsuarioLogado);
            EmiteMensagem(reuniaoApp.Entidade.ObterMensagens());

            if (reuniaoApp.Entidade.EhValido) return RedirectToAction("Visualizar", "Reuniao", new { id = reuniaoApp.Entidade.Codigo });

            return RedirectToAction("Visualizar", new { id });
        }

        private VisualizarReuniaoPautaViewModel ConfigurarViewModelVisualizar(VisualizarReuniaoPautaViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAutoInfracao"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Processo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ReuniaoConvocacao"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ReuniaoConvocado"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Reuniao"));
            return viewModel;
        }
    }
}