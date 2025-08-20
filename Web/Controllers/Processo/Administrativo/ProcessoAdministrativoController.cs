namespace MVC.Controllers.Processo.Administrativo
{
    using System;
    using Application.Interfaces.Modules.Administracao.Servico;
    using Application.Interfaces.Modules.Administracao;
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.Arquivo;
    using Application.Interfaces.Modules.Cadastro.Arquivo.Documento;
    using Application.Interfaces.Modules.Processo;
    using Application.Interfaces.Modules.Processo.Administrativo;
    using Application.Interfaces.Modules.Processo.Administrativo.Classificacao;
    using Application.Interfaces.Modules.Processo.Administrativo.Manutencao;
    using Application.ViewModel.Administracao;
    using Application.ViewModel.Administracao.Servico;
    using Application.ViewModel.Processo.Administrativo.NovoAlterar;
    using Application.ViewModel.Processo.Administrativo.Visualizar;
    using Architecture;
    using AutoMapper;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    public partial class ProcessoAdministrativoController : BaseController
    {
        private const string controller = "ProcessoAdministrativo";
        private readonly IConsultaProcessoAdministrativoApplication _consultaProcessoAdministrativoApp;
        private readonly IServicoApplication _servicoApp;
        private readonly IAreaApplication _areaApp;
        private readonly IPessoaApplication _pessoaApp;
        private readonly IProcessoAdministrativoApplication _processoAdministrativoApp;
        private readonly IUsuarioApplication _usuarioApp;
        private readonly IDocumentoApplication _documentoApp;
        private readonly IProcessoMotivoApplication _processoMotivoApp;
        private readonly IConsultaProcessoAdmControleAssinaturaApplication _consultaProcessoAdmControleAssinaturaApp;
        private readonly ICargoApplication _cargoApp;
        private readonly IAnexoApplication _anexoApp;
        private readonly IProcessoAdmDocumentoApplication _processoAdmDocumentoApp;
        private readonly IVersaoApplication _versaoApplication;
        private readonly IClassificacaoProcessoAdmApplication _classificacaoProcessoAdmApp;
        private readonly IProcessoAdmLogGeracaoPdfApplication _processoAdmLogGeracaoPdfApp;
        private readonly ICienciaDocumentoProcessoAdministrativoApplication _cienciaDocumentoProcessoAdministrativoApp;
        private readonly IConsultaProcessoAdmDocumentoApplication _consultaProcessoAdmDocumentoApp;
        private readonly IConsultaProcessoAdmDocumentoCienciaApplication _consultaProcessoAdmDocumentoCienciaApp;
        private readonly IConsultaProcessoAdmAssinaturaJaRealizadaApplication consultaProcessoAdmDocumentosJaAssinadosApp;

        public ProcessoAdministrativoController(IConsultaProcessoAdministrativoApplication consultaProcessoAdministrativoApp, IServicoApplication servicoApp, IAreaApplication areaApp, IPessoaApplication pessoaApp,
            IProcessoAdministrativoApplication processoAdministrativoApp, IProcessoAdmInteressadoApplication processoAdmInteressadoApp, IUsuarioApplication usuarioApp, IDocumentoApplication documentoApp,
            IProcessoMotivoApplication processoMotivoApp, IConsultaProcessoAdmControleAssinaturaApplication consultaProcessoAdmControleAssinaturaApp, ICargoApplication cargoApp, IAnexoApplication anexoApp, IProcessoAdmLogGeracaoPdfApplication processoAdmLogGeracaoPdfApp,
            ICienciaDocumentoProcessoAdministrativoApplication cienciaDocumentoProcessoAdministrativoApp, IProcessoAdmDocumentoApplication processoAdmDocumentoApp, IVersaoApplication versaoApplication,
            ITipoPublicacaoProcessoAdmApplication tipoPublicacaoProcessoAdmApp, IClassificacaoProcessoAdmApplication classificacaoProcessoAdmApp, IConsultaProcessoAdmDocumentoApplication consultaProcessoAdmDocumentoApp,
            IConsultaProcessoAdmDocumentoCienciaApplication consultaProcessoAdmDocumentoCienciaApp, IConsultaProcessoAdmAssinaturaJaRealizadaApplication consultaProcessoAdmDocumentosJaAssinadosApp)
        {
            _processoAdmInteressadoApp = processoAdmInteressadoApp;
            _consultaProcessoAdministrativoApp = consultaProcessoAdministrativoApp;
            _servicoApp = servicoApp;
            _areaApp = areaApp;
            _pessoaApp = pessoaApp;
            _processoAdministrativoApp = processoAdministrativoApp;
            _usuarioApp = usuarioApp;
            _documentoApp = documentoApp;
            _processoMotivoApp = processoMotivoApp;
            _consultaProcessoAdmControleAssinaturaApp = consultaProcessoAdmControleAssinaturaApp;
            _cargoApp = cargoApp;
            _processoAdmLogGeracaoPdfApp = processoAdmLogGeracaoPdfApp;
            _anexoApp = anexoApp;
            _processoAdmDocumentoApp = processoAdmDocumentoApp;
            _versaoApplication = versaoApplication;
            _classificacaoProcessoAdmApp = classificacaoProcessoAdmApp;
            _cienciaDocumentoProcessoAdministrativoApp = cienciaDocumentoProcessoAdministrativoApp;
            _tipoPublicacaoProcessoAdmApp = tipoPublicacaoProcessoAdmApp;
            _consultaProcessoAdmDocumentoApp = consultaProcessoAdmDocumentoApp;
            _consultaProcessoAdmDocumentoCienciaApp = consultaProcessoAdmDocumentoCienciaApp;
            this.consultaProcessoAdmDocumentosJaAssinadosApp = consultaProcessoAdmDocumentosJaAssinadosApp;
        }


        [LogAcesso]
        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = PrepararVisualizacao(id);

            if (viewModel == null) return RedirectToAction("Index");

            if (viewModel.NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito)
            {
                var confirmarVm = Mapper.Map<ConfirmarVisualizarProcessoAdministrativoViewModel>(viewModel);

                return View("~/Views/Processo/Administrativo/Visualizar/ConfirmarVisualizarRestrito.cshtml", confirmarVm);
            }

            return View("~/Views/Processo/Administrativo/Visualizar/Visualizar.cshtml", viewModel);
        }


        [LogAcesso]
        [PermissaoAcesso("VisualizarInteressado", controller)]
        public ActionResult VisualizarInteressado(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAdministrativoApp.ObterProcessoParaVisualizacaoPorGuid(id, UsuarioLogado);

            if (viewModel == null) return RedirectToAction("Index");

            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);


            if (viewModel.NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito)
            {
                var confirmarVm = Mapper.Map<ConfirmarVisualizarProcessoAdministrativoViewModel>(viewModel);

                return View("~/Views/Processo/Administrativo/Visualizar/Interessado/ConfirmarVisualizarRestrito.cshtml", confirmarVm);
            }

            return View("~/Views/Processo/Administrativo/Visualizar/Interessado/Visualizar.cshtml", viewModel);
        }



        [AllowAnonymous]//Utilizado tb na consulta publica 
        public PartialViewResult MenuDocumentosVisualizar(Guid id, int? pagina)
        {
            var viewModel =
                _processoAdministrativoApp.ObterDocumentosAtivosPaginado(
                    new MenuDocumentoVisualizarProcessoAdmViewModel { Id = id, PaginaAtual = pagina ?? 0 });

            if (viewModel == null) return null;

            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaDocumentosListaMenu.cshtml", viewModel);
        }


        [AllowAnonymous]//Utilizado tb na consulta publica 
        public PartialViewResult MenuDocumentosVolumeVisualizar(Guid id, int? volume)
        {
            var viewModel = _processoAdministrativoApp.ObterDocumentosAtivosPorVolume(new MenuDocumentoVisualizarProcessoAdmViewModel { Id = id, PaginaAtual = volume ?? 0 });

            if (viewModel == null) return null;

            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaDocumentosListaMenu.cshtml", viewModel);
        }


        [AllowAnonymous]//Utilizado tb na consulta publica 
        public PartialViewResult CarregarDocumentoVisualizacao(int id, string codigo)
        {
            var viewModel = UsuarioEstaLogado ? _processoAdmDocumentoApp.ObterPorIDeCodigoVerificador(id, codigo, UsuarioLogado) : _processoAdmDocumentoApp.ObterPorIDeCodigoVerificador(id, codigo);

            if (viewModel == null) return null;

            if (UsuarioEstaLogado)
                viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaDocumento.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Visualizar", controller)]
        public ActionResult VisualizarRestrito(ConfirmarVisualizarProcessoAdministrativoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _usuarioApp.ConfirmarAutenticacao(UsuarioLogado.CPF, viewModel.Senha);
            if (!_usuarioApp.Entidade.EhValido)
            {
                EmiteMensagem(_usuarioApp.Entidade.ObterMensagens());
                return View("~/Views/Processo/Administrativo/Visualizar/ConfirmarVisualizarRestrito.cshtml", viewModel);
            }

            var viewModelVisualizar = PrepararVisualizacao(viewModel.ProcessoAdministrativoID);
            if (viewModelVisualizar == null) return RedirectToAction("Index");

            return View("~/Views/Processo/Administrativo/Visualizar/Visualizar.cshtml", viewModelVisualizar);
        }

        [HttpPost, PermissaoAcesso("VisualizarInteressado", controller)]
        public ActionResult VisualizarRestritoInteressado(ConfirmarVisualizarProcessoAdministrativoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _usuarioApp.ConfirmarAutenticacao(UsuarioLogado.CPF, viewModel.Senha);
            if (!_usuarioApp.Entidade.EhValido)
            {
                EmiteMensagem(_usuarioApp.Entidade.ObterMensagens());
                return View("~/Views/Processo/Administrativo/Visualizar/Interessado/ConfirmarVisualizarRestrito.cshtml", viewModel);
            }

            var viewModelVisualizar = PrepararVisualizacao(viewModel.ProcessoAdministrativoID);
            if (viewModelVisualizar == null) return RedirectToAction("Index");

            return View("~/Views/Processo/Administrativo/Visualizar/Interessado/Visualizar.cshtml", viewModelVisualizar);
        }


        [PermissaoAcesso("Visualizar", controller)]
        public JsonResult ObterUsuariosPorNomeCpfEmailSelect2(Select2Query param)
        {
            return Json(_usuarioApp.ObterUsuariosAtivosPorNomeCpfEmailSelect2(param), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("Receber", controller)]
        public ActionResult Receber(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdministrativoApp.Receber(id, UsuarioLogado);

            if (!_processoAdministrativoApp.Entidade.EhValido) return AlertErro(_processoAdministrativoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAdministrativoApp.Entidade.ObterMensagens());
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id));
        }

        private VisualizarProcessoAdministrativoViewModel PrepararVisualizacao(int processoAdministrativoID)
        {
            var viewModelVisualizar = _processoAdministrativoApp.ObterProcessoParaVisualizacao(processoAdministrativoID, UsuarioLogado);

            if (viewModelVisualizar == null) return null;

            viewModelVisualizar.UsuarioLogado = UsuarioLogado;
            viewModelVisualizar.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModelVisualizar;
        }
        private NovoAlterarProcessoAdministrativoViewModel PrepararAlterarOuNovo(NovoAlterarProcessoAdministrativoViewModel viewModel)
        {
            viewModel = viewModel ?? new NovoAlterarProcessoAdministrativoViewModel();
            viewModel.AreasDeOrigem = _areaApp.ObterAreasAtivasVinculadasAoUsuarioComAreaSelecionada(UsuarioLogado.PessoaID, viewModel.AreaOrigemID ?? 0);
            if (viewModel.AreasDeOrigem.Count == 1) viewModel.AreasDeOrigem.First().Selected = true;

            viewModel.AreasInteressadas = new List<AreaViewModel> { _areaApp.ObterAreaPorID(viewModel.AreaInteressadaID ?? 0) };
            viewModel.Servicos = _servicoApp.ObterServicosAtivosDeProcessoAdministrativoPorAreaSelect2(viewModel.AreaInteressadaID ?? 0, UsuarioLogado).Select(x => new ServicoViewModel { ServicoID = (int)x.id, Descricao = x.text.ToString() }).ToList();
            viewModel.UsuarioLogado = UsuarioLogado;
            return viewModel;
        }
    }
}