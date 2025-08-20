namespace MVC.Controllers.Art
{
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Art.ArtSubstituicao;
    using Application.Interfaces.Modules.Art.Atividade;
    using Application.Interfaces.Modules.Art.Cub;
    using Application.Interfaces.Modules.Art.Tos;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.ViewModel.Art;
    using Application.ViewModel.Relatorios;
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    public partial class ArtController : BaseController
    {
        private const string controller = "Art";
        protected readonly IValidaAnuidadeEmpresaApplication ValidaAnuidadeEmpresaApp;
        protected readonly IArtApplication ArtApp;
        protected readonly ICubAtividadeTipoObraServicoArtApplication CubAtividadeTipoObraServicoArtApp;
        protected readonly IValidaAnuidadeProfissionalApplication ValidaAnuidadeProfissionalApp;
        protected readonly IArtSubstituicaoApplication ArtSubstituicaoApp;
        protected readonly IEmissaoArtApplication _emissaoArtApp;
        protected readonly IEmpresaSistemaApplication empresaSistemaApp;
        protected readonly INivelOperacaoArtApplication nivelOperacaoArtApp;
        protected readonly IConsultaAtividadeArtApplication consultaAtividadeArtApp;
        protected readonly IUnidadeAtividadeArtApplication unidadeAtividadeArtApp;
        protected readonly IContratanteArtApplication _contratanteArtApp;
        protected readonly IMunicipioApplication _municipioApp;
        protected readonly IProfissionalSistemaApplication profissionalSistemaApp;
        protected readonly IConvenioApplication _convenioApp;
        private readonly IEntidadeClasseApplication entidadeClasseApp;
        private readonly IConsultaArtApplication _consultaArtApp;
        private readonly ITipoObraServicoArtApplication _tipoObraServicoArtApp;
        private readonly IEnviarEmail _enviarEmail;
        private readonly IConsultaArtSolicitacaoApplication consultaArtSolicitacaoApp;

        public ArtController(IValidaAnuidadeEmpresaApplication validaAnuidadeEmpresaApplication, IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApplication, IArtApplication artApp,
            IArtSubstituicaoApplication artSubstituicaoApp, IConsultaArtApplication consultaArtApp, ITipoObraServicoArtApplication tipoObraServicoArtApp,
            ICubAtividadeTipoObraServicoArtApplication cubAtividadeTipoObraServicoArtApp, IEnviarEmail enviarEmail, IEmissaoArtApplication emissaoArtApp,
            IEmpresaSistemaApplication empresaSistemaApp, INivelOperacaoArtApplication nivelOperacaoArtApp, IConsultaAtividadeArtApplication consultaAtividadeArtApp, IUnidadeAtividadeArtApplication unidadeAtividadeArtApp,
            IContratanteArtApplication contratanteArtApp, IMunicipioApplication municipioApp, IProfissionalSistemaApplication profissionalSistemaApp, IEntidadeClasseApplication entidadeClasseApp,
            IConvenioApplication convenioApp, IConsultaArtSolicitacaoApplication consultaArtSolicitacaoApp)
        {
            ArtApp = artApp;
            ArtSubstituicaoApp = artSubstituicaoApp;
            _enviarEmail = enviarEmail;
            _consultaArtApp = consultaArtApp;
            _tipoObraServicoArtApp = tipoObraServicoArtApp;
            CubAtividadeTipoObraServicoArtApp = cubAtividadeTipoObraServicoArtApp;
            ValidaAnuidadeEmpresaApp = validaAnuidadeEmpresaApplication;
            ValidaAnuidadeProfissionalApp = validaAnuidadeProfissionalApplication;
            _emissaoArtApp = emissaoArtApp;
            this.empresaSistemaApp = empresaSistemaApp;
            this.nivelOperacaoArtApp = nivelOperacaoArtApp;
            this.consultaAtividadeArtApp = consultaAtividadeArtApp;
            this.unidadeAtividadeArtApp = unidadeAtividadeArtApp;
            _contratanteArtApp = contratanteArtApp;
            _municipioApp = municipioApp;
            this.profissionalSistemaApp = profissionalSistemaApp;
            this.entidadeClasseApp = entidadeClasseApp;
            _convenioApp = convenioApp;
            this.consultaArtSolicitacaoApp = consultaArtSolicitacaoApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaArtViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                UsuarioLogado = UsuarioLogado,
                AtividadesArt = UsuarioLogado.EhFuncionarioDoCrea
                    ? consultaAtividadeArtApp.ObterAtividadesUtilizadasEmArt()
                    : consultaAtividadeArtApp.ObterAtividadesArtPorProfissionalID(UsuarioLogado.PessoaID)
            };

            return View("~/Views/Art/Manutencao/Index.cshtml", !UsuarioLogado.EhFuncionarioDoCrea ? Pesquisar(viewModel) : viewModel);
        }

        [PermissaoAcesso("Index", controller), HttpPost]
        public ActionResult Filtrar(PesquisaArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Art/Manutencao/_Filtrar.cshtml", Pesquisar(viewModel));
        }

        [PermissaoAcesso("Excluir", controller), HttpPost]
        public ActionResult Excluir(int id, PesquisaArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelArt = ArtApp.Excluir(id, UsuarioLogado);
            EmiteMensagem(viewModelArt.ObterMensagens());
            return PartialView("~/Views/Art/Manutencao/_Filtrar.cshtml", Pesquisar(viewModel));
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = ArtApp.ObterVisualizacao(id, UsuarioLogado);

            if (viewModel.EhValido)
            {
                viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
                viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ReceitaAgronomica"));
                return View("~/Views/Art/Visualizar.cshtml", viewModel);
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("VisualizarDetalhado", controller)]
        public ActionResult VisualizarDetalhado(int id)
        {
            if (!UsuarioEstaLogado) RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = ArtApp.ObterVisualizacao(id, UsuarioLogado);

            if (viewModel.EhValido) return View("~/Views/Art/VisualizarDetalhado/Visualizar.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult Imprimir(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirArt", new { id })));
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImprimirArt(int id)
        {
            var viewModel = ArtApp.ValidarImpressaoArt(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
                return new EmitirRelatorio(ArtApp.EmitirRelatorioArt(id, WebConfig.EnderecoDaAplicacao));

            return null;
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImpressaoDocumentacao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = ArtApp.ValidarImpressaoArt(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido)
                return RedirectToAction("Index");

            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina("Boleto");

            return View("~/Views/Art/ImpressaoDocumentacao.cshtml", viewModel);
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImprimirARTsIndividuais(ImpressaoDocumentacaoViewModel viewModel)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirARTIndividual", new { id = viewModel.ArtID, contratantes = viewModel.ObterContratantesIDsStr() })));
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImprimirARTIndividual(int id, string contratantes)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            try
            {
                List<int> contratantsIDs = contratantes?.Split(',').Select(x => x.StrToInt32()).ToList();

                var viewModel = ArtApp.ValidarImpressaoArt(id, UsuarioLogado, contratantsIDs);

                if (viewModel.EhValido)
                    return new EmitirRelatorio(ArtApp.EmitirRelatorioArt(id, WebConfig.EnderecoDaAplicacao, contratantsIDs));

                return AlertErro(viewModel.ObterMensagens());
            }
            catch (Exception e)
            {
                new NLogLogger().Error(e);
            }
            return null;
        }

        [PermissaoAcesso("ImprimirBoleto", controller)]
        public ActionResult ImprimirBoleto(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = ArtApp.ValidarImpressaoBoleto(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            return viewModel.EhValido ? RedirectToAction("ImprimirBoleto", "Boleto", new { id = viewModel.BoletoID }) : RedirectToAction("Index", "Home");
        }

        [PermissaoAcesso("Substituir", controller)]
        public ActionResult Substituir(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.Substituir(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToRouteResultAposSubstituirOuCopiar(viewModel.TipoArtValorID, viewModel.ArtID);
        }

        [PermissaoAcesso("Substituir", controller)]
        public ActionResult SubstituirArt()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Art/SubstituirArt.cshtml", new SubstituicaoArtLegadoViewModel());
        }

        [PermissaoAcesso("Substituir", controller)]
        public ActionResult PesquisarARTLegado(SubstituicaoArtLegadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.ArtLegado = _emissaoArtApp.ObterArtLegadoParaSubstituir(viewModel.NumeroArt, UsuarioLogado);

            if (!viewModel.ArtLegado.EhValido) EmiteMensagem(viewModel.ArtLegado.ObterMensagens(), true);

            return PartialView("~/Views/Art/_ArtLegado.cshtml", viewModel);
        }

        [PermissaoAcesso("Substituir", controller)]
        public ActionResult SubstituirLegado(string numeroArt)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.EmitirSubstituicaoArtLegado(numeroArt, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            return RedirectToRouteResultAposSubstituirOuCopiar(viewModel.TipoArtValorID, viewModel.ArtID);
        }

        [HttpGet, PermissaoAcesso("ConfirmarSubstituicao", controller)]
        public ActionResult ConfirmarSubstituicao(AprovacaoSubstituicaoArtLegadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Art/_ModalAprovacaoSubstituicaoArtLegado.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("ConfirmarSubstituicao", controller)]
        public ActionResult SalvarConfirmarSubstituicao(AprovacaoSubstituicaoArtLegadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _emissaoArtApp.DeferirIndeferirSubstituicaoLegado(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());

            return PartialView("~/Views/Art/Manutencao/_Filtrar.cshtml", Pesquisar(viewModel));
        }

        public ActionResult PesquisarArtAtivas(PesquisaArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = consultaArtSolicitacaoApp.ObterArtsAtivasComSistemaLegadoParaEfetuarSolicitacao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return View("~/Views/Art/Componentes/_PesquisaArt.cshtml", viewModel);
        }

        public ActionResult PesquisarArtBaixadas(PesquisaArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = consultaArtSolicitacaoApp.ObterArtsBaixadasComSistemaLegadoParaEfetuarSolicitacao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return View("~/Views/Art/Componentes/_PesquisaArt.cshtml", viewModel);
        }

        public ActionResult PesquisarArtConcluidasAposteriori(PesquisaArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = consultaArtSolicitacaoApp.ObterArtsConcluidasAposterioriParaEfetuarSolicitacao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return View("~/Views/Art/Componentes/_PesquisaArt.cshtml", viewModel);
        }

        [HttpGet]
        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, CancelarArtViewModel viewModel)
        {
            ArtApp.Obter(id);
            if (!ArtApp.Entidade.EhValido) return AlertErro(ArtApp.Entidade.ObterMensagens());

            viewModel.ArtID = id;
            viewModel.Numero = ArtApp.Entidade.Numero;
            return PartialView("~/Views/Art/_ModalCancelar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(CancelarArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = ArtApp.Cancelar(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());

            return PartialView("~/Views/Art/Manutencao/_Filtrar.cshtml", Pesquisar(viewModel));
        }

        [PermissaoAcesso("Copiar", controller)]
        public ActionResult Copiar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.Copiar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            return RedirectToRouteResultAposSubstituirOuCopiar(viewModel.TipoArtValorID, viewModel.ArtID);
        }

        protected void MontaDropMunicipio(EnderecoArtViewModel dados)
        {
            dados = dados ?? new EnderecoArtViewModel();
            dados.UnidadeFederativaID = dados.UnidadeFederativaID ?? EUF.MS;
            dados.Municipios = _municipioApp.ObterPorUF(dados.UnidadeFederativaID.Descricao()).ToList();
        }

        protected EmpresaContratadaArtViewModel ConfigurarViewModelEmpresaContratada(EmpresaContratadaArtViewModel viewModel)
        {
            if (!viewModel.EhSubstituicaoLegado)
                viewModel.Empresas = viewModel.EhSubstituicao ? empresaSistemaApp.ObterTodasEmpresasQueProfissionalEhOuJaFoiQuadroTecnico(UsuarioLogado.PessoaID) : empresaSistemaApp.ObterEmpresasEmQueProfissionalEhQuadroTecnico(UsuarioLogado.PessoaID);

            viewModel.ConfigurarEmpresaContratada();
            return viewModel;
        }

        private RedirectToRouteResult RedirectToRouteResultAposSubstituirOuCopiar(ETipoArt tipo, int artID)
        {
            switch (tipo)
            {
                case ETipoArt.OBRA_SERVIÇO:
                    return RedirectToAction("TipoParticipacaoTecnica", "ArtObraServico", new { id = artID });
                case ETipoArt.MULTIPLA_MENSAL:
                    return RedirectToAction("Empresa", "ArtMultiplaMensal", new { id = artID });
                case ETipoArt.CARGO__FUNÇÃO:
                    return RedirectToAction("DadosContratante", "Art", new { id = artID });
            }

            return RedirectToAction("Index");
        }
        private PesquisaArtViewModel Pesquisar(PesquisaArtViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaArtApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ArtObraServico"));
            return viewModel;
        }
        private IEnumerable<SelectListItem> ObterEntidadeClasse(string selecionada)
        {
            IEnumerable<SelectListItem> entidades = new List<SelectListItem> { new SelectListItem { Text = "NENHUMA", Value = null, Selected = string.IsNullOrWhiteSpace(selecionada) } };

            entidades = entidades.Union(entidadeClasseApp.ObterTodasAtivas());

            return entidades;
        }
    }
}