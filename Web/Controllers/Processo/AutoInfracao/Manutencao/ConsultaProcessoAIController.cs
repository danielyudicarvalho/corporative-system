namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao.Manutencao;
    using Application.ViewModel.Processo.AutoInfracao.Manutencao.Julgado;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {
        [PermissaoAcesso("Index", _controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/AutoInfracao/Manutencao/Index.cshtml", new ConsultaProcessoAutoInfracaoViewModel
            {
                Irregularidades = _irregularidadeFiscalizadaApp.ObterTodasAtivasSelectList(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller),
                Relatores = _profissionalSistemaApp.ObterProfissionaisRelatoresQuePossuamProcessosAiRelatados(),
                UsuariosAssinadores = _usuarioApp.ObterUsuariosComDocumentoPendenteDeAssinaturaNoProcessoAISelectList(),               
            });
        }

        [HttpPost, PermissaoAcesso("Index", _controller)]
        public ActionResult ConsultaProcessoPaginacao(ConsultaProcessoAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/AutoInfracao/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }


        [PermissaoAcesso("Index", _controller)]
        public JsonResult ObterMotivosPorSituacaoProcessoAdmSelect2(ESituacaoProcessoAdministrativo situacaoProcessoAdministrativo)
        {
            return Json(_processoMotivoApp.ObteterUtilizadosPorSituacaoProcessoAdm(situacaoProcessoAdministrativo), JsonRequestBehavior.AllowGet);
        }


        [PermissaoAcesso("Index", _controller)]
        public JsonResult ObterTodasInstanciasAtivasPorNivelSelect2(ENivelInstanciaProcesso nivelInstancia)
        {
            return Json(_processoAIInstanciaJulgadoraApp.ObterTodasAtivasPorNivelSelect2(nivelInstancia), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", _controller)]
        public JsonResult ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelatoSelect2()
        {
            return Json(_profissionalSistemaApp.ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelatoSelect2(), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", _controller)]
        public JsonResult ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnicaSelect2()
        {
            return Json(_profissionalSistemaApp.ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnicaSelect2(), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", _controller)]
        public JsonResult ObterAnalistaRelatoresDiligenciaImpedimentoEmProcessoAutoInfracaoSelect2(ESituacaoProcessoAutoInfracao situacao)
        {
            return Json(_processoAutoInfracaoApp.ObterAnalistaRelatoresDiligenciaImpedimentoEmProcessoAutoInfracaoSelect2(situacao), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", _controller)]
        public JsonResult ObterUsuarioAssinadoresPorTipoDocumentoSelect2(ETipoDocumentoProcessoAutoInfracao tipoDocumento)
        {
            return Json(_usuarioApp.ObterUsuarioAssinadoresPorTipoDocumentoProcessoAutoInfracaoSelect2(tipoDocumento), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("IndexAguardandoRelato", _controller)]
        public ActionResult IndexAguardandoRelato()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaProcessoAutoInfracaoViewModel { Irregularidades = _irregularidadeFiscalizadaApp.ObterTodasAtivasSelectList() };
            viewModel = ConsultaAguardandoRelato(viewModel);
            viewModel.PaginaAtual = 1;
            return View("~/Views/Processo/AutoInfracao/Manutencao/AguardandoRelato/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("IndexAguardandoRelato", _controller)]
        public ActionResult ConsultaProcessoAguardandoRelatoPaginacao(ConsultaProcessoAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/AutoInfracao/Manutencao/AguardandoRelato/_ResultadoPaginacao.cshtml", ConsultaAguardandoRelato(viewModel));
        }

        [PermissaoAcesso("IndexRelatado", _controller)]
        public ActionResult IndexRelatado()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaProcessoAutoInfracaoViewModel
            {
                Irregularidades = _irregularidadeFiscalizadaApp.ObterTodasAtivasSelectList(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller)
            };
            viewModel = ConsultaRelatado(viewModel);
            viewModel.PaginaAtual = 1;
            return View("~/Views/Processo/AutoInfracao/Manutencao/Relatado/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("IndexRelatado", _controller)]
        public ActionResult ConsultaProcessoRelatadoPaginacao(ConsultaProcessoAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/AutoInfracao/Manutencao/Relatado/_ResultadoPaginacao.cshtml", ConsultaRelatado(viewModel));
        }

        [PermissaoAcesso("IndexJulgado", _controller)]
        public ActionResult IndexJulgado()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/AutoInfracao/Manutencao/Julgado/Index.cshtml", new ConsultaProcessoAutoInfracaoJulgadoViewModel { Irregularidades = _irregularidadeFiscalizadaApp.ObterTodasAtivasExibindoInfracaoPenalidadeSelectList() });
        }

        [HttpPost, PermissaoAcesso("IndexJulgado", _controller)]
        public ActionResult ConsultaProcessoJulgadoPaginacao(ConsultaProcessoAutoInfracaoJulgadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/AutoInfracao/Manutencao/Julgado/_ResultadoPaginacao.cshtml", ConsultaJulgado(viewModel));
        }

        [PermissaoAcesso("IndexJulgado", _controller)]
        public JsonResult ObterTodosOsMotivosPorSituacaoNulidadeJulgamentoSelect2(int? processoInstanciaID)
        {
            return Json(_consultaProcessoAIJulgadoApp.ObterTodosOsMotivosPorSituacaoNulidadeSelect2(processoInstanciaID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("IndexAguardandoInstrucaoTecnica", _controller)]
        public ActionResult IndexAguardandoInstrucaoTecnica()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaProcessoAutoInfracaoViewModel { Irregularidades = _irregularidadeFiscalizadaApp.ObterTodasAtivasSelectList() };
            viewModel = ConsultaAguardandoInstrucaoTecnica(viewModel);
            viewModel.PaginaAtual = 1;
            return View("~/Views/Processo/AutoInfracao/Manutencao/AguardandoInstrucaoTecnica/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("IndexAguardandoInstrucaoTecnica", _controller)]
        public ActionResult ConsultaProcessoAguardandoInstrucaoTecnicaPaginacao(ConsultaProcessoAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/AutoInfracao/Manutencao/AguardandoInstrucaoTecnica/_ResultadoPaginacao.cshtml", ConsultaAguardandoInstrucaoTecnica(viewModel));
        }

        private ConsultaProcessoAutoInfracaoViewModel Consulta(ConsultaProcessoAutoInfracaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaProcessoAIApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return viewModel;
        }
        private ConsultaProcessoAutoInfracaoViewModel ConsultaAguardandoRelato(ConsultaProcessoAutoInfracaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaProcessoAIApp.ConsultarProcessosAguardandoRelatoPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return viewModel;
        }
        private ConsultaProcessoAutoInfracaoViewModel ConsultaRelatado(ConsultaProcessoAutoInfracaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaProcessoAIApp.ConsultarProcessosRelatadoPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return viewModel;
        }
        private ConsultaProcessoAutoInfracaoJulgadoViewModel ConsultaJulgado(ConsultaProcessoAutoInfracaoJulgadoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaProcessoAIJulgadoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return viewModel;
        }
        private ConsultaProcessoAutoInfracaoViewModel ConsultaAguardandoInstrucaoTecnica(ConsultaProcessoAutoInfracaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaProcessoAIApp.ConsultarProcessosAguardandoInstrucaoTecnicaPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return viewModel;
        }
    }
}