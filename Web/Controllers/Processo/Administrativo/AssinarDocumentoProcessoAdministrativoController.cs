namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Processo.Administrativo.Documento.Assinatura;
    using Architecture;
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes.Administracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ProcessoAdministrativoController
    {
        [PermissaoAcesso("Assinar", controller)]
        public ActionResult Assinar()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdmDocumentoApp.DesbloquearDocumentoParaAssinatura(UsuarioLogado);
            return View("~/Views/Processo/Administrativo/Documento/Assinar/Assinar.cshtml", ConsultaAssinarDocumento(new ConsultaAssinarDocumentoProcessoAdmViewModel()));
        }

        [HttpPost, PermissaoAcesso("Assinar", controller)]
        public ActionResult ConsultaDocumentosPendentesDeAssinatura(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/Administrativo/Documento/Assinar/_Assinar.cshtml", ConsultaAssinarDocumento(viewModel));
        }

        [PermissaoAcesso("Assinar", controller), HttpPost]
        public ActionResult AssinarLogin(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.ConfigurarAssinaturaLogin();
            if (!viewModel.ValidarSelecao()) return AlertErro(viewModel.ObterMensagens());

            _processoAdmDocumentoApp.AssinarDocumento(viewModel, UsuarioLogado, WebConfig.NomeDoBancoArquivoAtivo);
            if (!_processoAdmDocumentoApp.Entidade.EhValido) return AlertErro(_processoAdmDocumentoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAdmDocumentoApp.Entidade.ObterMensagens());
            return null;
        }

        [PermissaoAcesso("Assinar", controller), HttpPost]
        public ActionResult BloquearDocumentoAssinaturaCertificado(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.ConfigurarAssinaturaCertificado();
            if (!viewModel.ValidarSelecao()) return AlertErro(viewModel.ObterMensagens());

            foreach (var solicitacao in viewModel.Solicitacoes.Where(x => x.Selecionado))
            {
                _processoAdmDocumentoApp.BloquearDocumentoParaAssinatura(solicitacao, UsuarioLogado);
                solicitacao.Bloqueado = _processoAdmDocumentoApp.Entidade.EhValido;
                AdicionarMensagens(_processoAdmDocumentoApp.Entidade.ObterMensagens());
            }

            if (!viewModel.ValidarBloqueioParaAssinaturaDigital()) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem();
            return null;
        }

        [PermissaoAcesso("Assinar", controller)]
        public ActionResult ConfigurarAssinaturaCertificado(int? cargoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var solicitacaoViewModel = _consultaProcessoAdmControleAssinaturaApp.ObterSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(UsuarioLogado.UsuarioID);
            var viewModel = new ConsultaAssinarDocumentoProcessoAdmViewModel
            {
                CargoID = cargoID,
                VersaoAssinador = _versaoApplication.ObterUltimaVersaoAtivaPorTipo(ETipoVersao.ASSINADOR_DIGITAL)?.NomeVersao,
                Solicitacoes = new List<SolicitacaoPendenteDeAssinaturaViewModel>()
            };

            if (solicitacaoViewModel != null)
            {
                solicitacaoViewModel.ArquivoBase64 = solicitacaoViewModel.ArquivoID.HasValue ? _anexoApp.ObterAnexoPdfBase64PorArquivoID(solicitacaoViewModel.ArquivoID.Value) : Convert.ToBase64String(solicitacaoViewModel.Texto.HtmlParaPdf(WebConfig.EnderecoDaAplicacao));
                solicitacaoViewModel.Selecionado = true;
                viewModel.Solicitacoes.Add(solicitacaoViewModel);
            }

            if (!viewModel.ValidarArquivosParaAssinaturaDigital()) return AlertErro(viewModel.ObterMensagens());

            return PartialView("~/Views/Processo/Administrativo/Documento/Assinar/_DocumentoSelecionadoCertificado.cshtml", viewModel);
        }

        [PermissaoAcesso("Assinar", controller), HttpPost]
        public ActionResult AssinarCertificado(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.ConfigurarDocumentoAssinado();
            _processoAdmDocumentoApp.AssinarDocumento(viewModel, UsuarioLogado, WebConfig.NomeDoBancoArquivoAtivo);

            if (!_processoAdmDocumentoApp.Entidade.EhValido) return AlertErro(_processoAdmDocumentoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAdmDocumentoApp.Entidade.ObterMensagens());
            var existe = _consultaProcessoAdmControleAssinaturaApp.ExisteSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(UsuarioLogado.UsuarioID);
            return Json(existe, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Assinador", controller)]
        public ActionResult Assinador()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/Administrativo/Assinador/VisualizarVersao.cshtml", _versaoApplication.ObterVersoesPorTipo(ETipoVersao.ASSINADOR_DIGITAL));
        }

        [HttpPost, PermissaoAcesso("Assinar", controller)]
        public ActionResult ConsultaDocumentoAssinaturaJaRealizadaPaginacao(ConsultaDocumentoJaAssinadoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var retornoViewModel = new ConsultaAssinarDocumentoProcessoAdmViewModel();
            retornoViewModel.Solicitacoes = _consultaProcessoAdmControleAssinaturaApp.ConsultarPaginacao(new ConsultaAssinarDocumentoProcessoAdmViewModel(), UsuarioLogado).Solicitacoes;
            
            retornoViewModel.SolicitacoesLogin = _consultaProcessoAdmControleAssinaturaApp.ConsultarPaginacao(new ConsultaAssinarDocumentoProcessoAdmViewModel(), UsuarioLogado).SolicitacoesLogin;
            retornoViewModel.SolicitacoesCertificado = _consultaProcessoAdmControleAssinaturaApp.ConsultarPaginacao(new ConsultaAssinarDocumentoProcessoAdmViewModel(), UsuarioLogado).SolicitacoesCertificado;
            retornoViewModel.SolicitacoesGovBr = _consultaProcessoAdmControleAssinaturaApp.ConsultarPaginacao(new ConsultaAssinarDocumentoProcessoAdmViewModel(), UsuarioLogado).SolicitacoesGovBr;
            retornoViewModel.Cargos = UsuarioLogado.EhFuncionarioDoCrea? _cargoApp.ObterTodosCargosAtivosPorPessoaID(UsuarioLogado.PessoaID).ToList() : new List<SelectListItem>();

            retornoViewModel.AbaAtualEhDocumentoAssinado = true;
            retornoViewModel.AssinaturaJaRealizada = viewModel;
            retornoViewModel.AssinaturaJaRealizada = ConsultaDocumentoAssinaturaJaRealizada(viewModel);
            return PartialView("~/Views/Processo/Administrativo/Documento/Assinar/_Assinar.cshtml", retornoViewModel);
        }

        [HttpPost, PermissaoAcesso("Assinar", controller)]
        public ActionResult ConsultaDocumentoAssinaturaJaRealizadaFiltroPaginacao(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Solicitacoes = _consultaProcessoAdmControleAssinaturaApp.ConsultarPaginacao(new ConsultaAssinarDocumentoProcessoAdmViewModel(), UsuarioLogado).Solicitacoes;

            viewModel.SolicitacoesLogin = _consultaProcessoAdmControleAssinaturaApp.ConsultarPaginacao(new ConsultaAssinarDocumentoProcessoAdmViewModel(), UsuarioLogado).SolicitacoesLogin;
            viewModel.SolicitacoesCertificado = _consultaProcessoAdmControleAssinaturaApp.ConsultarPaginacao(new ConsultaAssinarDocumentoProcessoAdmViewModel(), UsuarioLogado).SolicitacoesCertificado;
            viewModel.SolicitacoesGovBr = _consultaProcessoAdmControleAssinaturaApp.ConsultarPaginacao(new ConsultaAssinarDocumentoProcessoAdmViewModel(), UsuarioLogado).SolicitacoesGovBr;
            viewModel.Cargos = UsuarioLogado.EhFuncionarioDoCrea ? _cargoApp.ObterTodosCargosAtivosPorPessoaID(UsuarioLogado.PessoaID).ToList() : new List<SelectListItem>();

            viewModel.AbaAtualEhDocumentoAssinado = true;
            viewModel.AssinaturaJaRealizada.PaginaAtual = viewModel.PaginaAtual;
            viewModel.AssinaturaJaRealizada = ConsultaDocumentoAssinaturaJaRealizada(viewModel.AssinaturaJaRealizada);
            return PartialView("~/Views/Processo/Administrativo/Documento/Assinar/_Assinar.cshtml", viewModel);
        }

        private ConsultaAssinarDocumentoProcessoAdmViewModel ConsultaAssinarDocumento(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaProcessoAdmControleAssinaturaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.AssinaturaJaRealizada = consultaProcessoAdmDocumentosJaAssinadosApp.ConsultarPaginacao(viewModel.AssinaturaJaRealizada, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.Cargos = UsuarioLogado.EhFuncionarioDoCrea ? _cargoApp.ObterTodosCargosAtivosPorPessoaID(UsuarioLogado.PessoaID).ToList() : new List<SelectListItem>();
            return viewModel;
        }
        private ConsultaDocumentoJaAssinadoProcessoAdmViewModel ConsultaDocumentoAssinaturaJaRealizada(ConsultaDocumentoJaAssinadoProcessoAdmViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaProcessoAdmDocumentosJaAssinadosApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}