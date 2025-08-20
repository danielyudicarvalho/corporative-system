namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Relatorios;
    using Application.ViewModel.Processo.Administrativo.Documento;
    using Application.ViewModel.Processo.Administrativo.Manutencao;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Helpers.ProcessoAdministrativo;
    using System.Linq;
    using System.Web.Mvc;
    public partial class ProcessoAdministrativoController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaProcessoAdministrativoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                AreasOrigem = _areaApp.ObterAreasOrigemNoProcessoAdministrativo(),
                AreasAtuais = _areaApp.ObterAreasAtuaisNoProcessoAdministrativo(),
                AreasInteressadas = _areaApp.ObterAreasInteressadasNoProcessoAdministrativo(),
                //SituacaoProcesso =  ESituacaoProcessoAdministrativo.ATIVO
            };

            return View("~/Views/Processo/Administrativo/Manutencao/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult Select2QueryObterUsuariosAtribuicao(Select2Query query)
        {
            var usuarios = _processoAdministrativoApp.ObterUsuariosAtribuicaoPorNomeOuCpf(query.q);
            var usuariosSelect2 = usuarios.Select(x => new Select2
            {
                id = x.UsuarioID,
                text = $"{x.Cpf.FormatarCPF()} - {x.Nome}"
            });

            return Json(usuariosSelect2, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterClassificacaoPorServicoSelect2(int servicoID)
        {
            var classificacoes = _classificacaoProcessoAdmApp.ObterClassificacoesPorServicoIDSelect2(servicoID);

            return Json(classificacoes, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterServicoPorAreaSelect2(int areaID)
        {
            return Json(_servicoApp.ObterServicosAtivosDeProcessoAdministrativoPorAreaSelect2(areaID, UsuarioLogado), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaProcessoPaginacao(ConsultaProcessoAdministrativoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);

            return PartialView("~/Views/Processo/Administrativo/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        [PermissaoAcesso("IndexInteressado", controller)]
        public ActionResult IndexInteressado()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaProcessoAdministrativoViewModel();
            viewModel.ConfirgurarIndexInteressado(UsuarioLogado);
            Consulta(ref viewModel);
            viewModel.NomeInteressado = UsuarioLogado.EhEmpresaSistema ? UsuarioLogado.NomeFantasia : UsuarioLogado.Nome;

            return View("~/Views/Processo/Administrativo/Manutencao/Interessado/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("IndexInteressado", controller)]
        public ActionResult ConsultaProcessoInteressadoPaginacao(ConsultaProcessoAdministrativoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.ConfirgurarIndexInteressado(UsuarioLogado);
            Consulta(ref viewModel);

            return PartialView("~/Views/Processo/Administrativo/Manutencao/Interessado/_ResultadoPaginacao.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GerarPdfProcessoAdministrativo", controller)]
        public ActionResult GerarPdfProcessoAdministrativo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("_Imprimir",new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfProcessoAdministrativo",new{id})));
        }

        [PermissaoAcesso("GerarPdfProcessoAdministrativo", controller)]
        public ActionResult ImprimirPdfProcessoAdministrativo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processoAdmLogGeracaoPdfViewModel = _processoAdmLogGeracaoPdfApp.ValidarParaGerarPdfDoProcesso(id, UsuarioLogado);
            if (!processoAdmLogGeracaoPdfViewModel.EhValido) return AlertErro(processoAdmLogGeracaoPdfViewModel.ObterMensagens());

            var viewModel = new ProcessoAdmLogGeracaoPdfViewModel
            {
                ProcessoAdministrativoID = id,
                DocumentosSelecionados = processoAdmLogGeracaoPdfViewModel.DocumentosValidosParaGeracao.Select(x => x.ProcessoAdmDocumentoID).ToList(),
                ComHistoricoProcesso = true,
                ComCapa = true
            };
            viewModel = ProcessoAdministrativoHelper.GerarCapaAssinaturasCienciasDocumentosTexto(viewModel, _processoAdmLogGeracaoPdfApp, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            var log = _processoAdmLogGeracaoPdfApp.GerarLogGeracaoPdf(viewModel, $"{WebConfig.EnderecoDaAplicacao}/ConsultaPublica/ValidarDocumentoProcessoAdministrativo?codigoVerificador=", UsuarioLogado);
            if (!log.EhValido) return AlertErro(log.ObterMensagens());

            return File(log.NovoPdf, "application/pdf");
        }

        private void Consulta(ref ConsultaProcessoAdministrativoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaProcessoAdministrativoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}