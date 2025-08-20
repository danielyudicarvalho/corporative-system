namespace MVC.Controllers.Fiscalizacao.FichaVisita
{
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.Arquivo.Documento;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Fiscalizacao.Cadastro;
    using Application.Interfaces.Modules.Fiscalizacao.Endereco;
    using Application.Interfaces.Modules.Fiscalizacao.Ficha;
    using Application.Interfaces.Modules.Processo.Administrativo;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Application.ViewModel.Fiscalizacao.FichaVisita.Manutencao;
    using Application.ViewModel.Relatorios;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Administracao;
    using Business.Logic.Cadastro;
    using Business.Logic.Cadastro.EmpresaSistema;
    using Business.Logic.Financeiro;
    using Business.Logic.Fiscalizacao;
    using Business.Logic.Fiscalizacao.Cadastro;
    using Business.Logic.Fiscalizacao.FichaVisita;
    using Business.Logic.Galera;
    using Business.Logic.Receiturario;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.Linq;
    using System.Web.Mvc;

    public partial class FichaVisitaController : BaseController
    {
        private const string _controller = "FichaVisita";
        private readonly FichaVisitaBusiness _business;
        private readonly AreaBusiness _areaBusiness;
        private readonly ConcluirFichaVisitaBusiness _concluirFichaVisitaBusiness;
        private readonly MunicipioBusiness _municipioBusiness;
        private readonly TipoFinalidadeBusiness _tipoFinalidadeBusiness;
        private readonly ResponsavelFichaVisitaBusiness _responsavelFichaVisitaBusiness;
        private readonly AtividadeResponsavelFichaVisitaBusiness _atividadeResponsavelFichaVisitaBusiness;
        private readonly AtividadeFiscalizadaBusiness _atividadeFiscalizadaBusiness;
        private readonly EmpresaSistemaBusiness _empresaSistemaBusiness;
        private readonly IrregularidadeFiscalizadaBusiness _irregularidadeFiscalizadaBusiness;
        private readonly ArtGaleraBusiness _artGaleraBusiness;
        private readonly BancoBusiness _bancoBusiness;
        private readonly EnderecoFiscalizacaoBusiness _enderecoFiscalizacaoBusiness;
        private readonly MotivoFiscalizacaoBusiness _motivoFiscalizacaoBusiness;
        private readonly PessoaBusiness _pessoaBusiness;
        private readonly FaseExecucaoFiscalizacaoBusiness _faseExecucaoFiscalizacaoBusiness;
        private readonly IEnderecoFiscalizacaoApplication _enderecoFiscalizacaoApp;
        private readonly IPessoaFisicaApplication _pessoaFisicaApp;
        private readonly IMunicipioApplication _municipioApp;
        private readonly IFichaVisitaApplication _fichaVisitaApp;
        private readonly ContratanteFichaVisitaBusiness _contratanteBusiness;
        private readonly ProprietarioFichaVisitaBusiness _proprietarioBusiness;
        private readonly IMotivoFiscalizacaoApplication _motivoFiscalizacaoApp;
        private readonly IConsultaArtFiscalizacaoApplication _consultaArtFiscalizacaoApp;
        private readonly IArtApplication _artApp;
        private readonly IUnidadeAtividadeArtApplication _unidadeAtividadeArtApp;
        private readonly IProcessoAdministrativoApplication _processoAdministrativoApp;
        private readonly IProcessoAdmDocumentoApplication _processoAdmDocumentoApp;
        private readonly IDocumentoApplication _documentoApp;
        private readonly IProcessoAdmLogGeracaoPdfApplication _processoAdmLogGeracaoPdfApp;
        private readonly IConsultaProfissionalSistemaApplication _consultaProfissionalSistemaApp;
        private readonly IPessoaJuridicaApplication pessoaJuridicaApp;
        private readonly IIrregularidadeFiscalizadaApplication irregularidadeFiscalizadaApplication;

        public FichaVisitaController(IEnderecoFiscalizacaoApplication enderecoFiscalizacaoApp, IMunicipioApplication municipioApp, IFichaVisitaApplication fichaVisitaApp,
            IMotivoFiscalizacaoApplication motivoFiscalizacaoApp, IPessoaFisicaApplication pessoaFisicaApp, IConsultaArtFiscalizacaoApplication consultaArtFiscalizacaoApp, IArtApplication artApp,
            IUnidadeAtividadeArtApplication unidadeAtividadeArtApp, IProcessoAdministrativoApplication processoAdministrativoApp,
            IProcessoAdmDocumentoApplication processoAdmDocumentoApp, IDocumentoApplication documentoApp, IProcessoAdmLogGeracaoPdfApplication processoAdmLogGeracaoPdfApp, 
            IConsultaProfissionalSistemaApplication consultaProfissionalSistemaApp, IPessoaJuridicaApplication pessoaJuridicaApp, IIrregularidadeFiscalizadaApplication irregularidadeFiscalizadaApplication)
        {
            _enderecoFiscalizacaoApp = enderecoFiscalizacaoApp;
            _municipioApp = municipioApp;
            _fichaVisitaApp = fichaVisitaApp;
            _motivoFiscalizacaoApp = motivoFiscalizacaoApp;
            _pessoaFisicaApp = pessoaFisicaApp;
            _business = new FichaVisitaBusiness();
            _areaBusiness = new AreaBusiness();
            _concluirFichaVisitaBusiness = new ConcluirFichaVisitaBusiness();
            _municipioBusiness = new MunicipioBusiness();
            tipoServicoFinalidadeBusiness = new TipoServicoFinalidadeBusiness();
            _tipoFinalidadeBusiness = new TipoFinalidadeBusiness();
            _responsavelFichaVisitaBusiness = new ResponsavelFichaVisitaBusiness();
            _atividadeResponsavelFichaVisitaBusiness = new AtividadeResponsavelFichaVisitaBusiness();
            _atividadeFiscalizadaBusiness = new AtividadeFiscalizadaBusiness();
            _empresaSistemaBusiness = new EmpresaSistemaBusiness();
            _irregularidadeFiscalizadaBusiness = new IrregularidadeFiscalizadaBusiness();
            _artGaleraBusiness = new ArtGaleraBusiness();
            _bancoBusiness = new BancoBusiness();
            culturaBusiness = new CulturaBusiness();
            fichaVisitaCedulaRuralItemBusiness = new FichaVisitaCedulaRuralItemBusiness();
            _obraServicoFichaVisitaBusiness = new ObraServicoFichaVisitaBusiness();
            _enderecoFiscalizacaoBusiness = new EnderecoFiscalizacaoBusiness();
            _proprietarioBusiness = new ProprietarioFichaVisitaBusiness();
            _contratanteBusiness = new ContratanteFichaVisitaBusiness();
            _motivoFiscalizacaoBusiness = new MotivoFiscalizacaoBusiness();
            _pessoaBusiness = new PessoaBusiness();
            _faseExecucaoFiscalizacaoBusiness = new FaseExecucaoFiscalizacaoBusiness();
            _consultaArtFiscalizacaoApp = consultaArtFiscalizacaoApp;
            _artApp = artApp;
            _unidadeAtividadeArtApp = unidadeAtividadeArtApp;
            _processoAdministrativoApp = processoAdministrativoApp;
            _processoAdmDocumentoApp = processoAdmDocumentoApp;
            _documentoApp = documentoApp;
            _processoAdmLogGeracaoPdfApp = processoAdmLogGeracaoPdfApp;
            _consultaProfissionalSistemaApp = consultaProfissionalSistemaApp;
            this.pessoaJuridicaApp = pessoaJuridicaApp;
            this.irregularidadeFiscalizadaApplication = irregularidadeFiscalizadaApplication;
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.NovaFicha();
            EmiteMensagem(_business.ObterMensagens());
            return _business.EhValido ? RedirectToAction("Fiscal", new { id = _business.Entidade.FichaVisitaID }) : RedirectToAction("Index");
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CopiarFicha(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.CopiarFicha(id);
            EmiteMensagem(_business.ObterMensagens());
            return _business.EhValido ? RedirectToAction("Fiscal", new { id = _business.Entidade.FichaVisitaID }) : RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult InserirPorArt(NovaFichaArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.NovaFichaPorART(viewModel.Art.ArtID);
            EmiteMensagem(_business.ObterMensagens());
            if (_business.EhValido) return Json(new { id = _business.Entidade.FichaVisitaID });

            return AlertErro(_business.ObterMensagens());
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult PesquisarArtNovaFicha(string numero)
        {
            var artViewModel = _artApp.ObterParaGerarNovaFichaVisita(numero);
            EmiteMensagem(artViewModel.ObterMensagens(), true);
            var viewModel = new NovaFichaArtViewModel { Art = artViewModel };
            return PartialView("~/Views/Fiscalizacao/FichaVisita/FichaArt/_ResultadoArt.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", _controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (_business.PodeEditar(id)) return RedirectToAction("Fiscal", new { id = _business.Entidade.FichaVisitaID });

            EmiteMensagem(_business.ObterMensagens());
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult PesquisarPessoa(string cpfCnpj)
        {
            var pessoa = _pessoaBusiness.ObterRestPorCpfCnpj(cpfCnpj);

            return !string.IsNullOrEmpty(pessoa.cpfCnpj) ? Json(pessoa,JsonRequestBehavior.AllowGet) : Json(string.Empty, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult PesquisarPessoaPorNome(string nome)
        {
            var retorno = pessoaJuridicaApp.ObterPessoaPorRazaoSocial(nome,ELimite.MAXIMO_POR_PAGINA.ToInt32()).ToList();
            retorno.AddRange(_pessoaFisicaApp.ObterPessoaPorNome(nome, ELimite.MAXIMO_POR_PAGINA.ToInt32()));
            return Json(retorno.ToList(), JsonRequestBehavior.AllowGet);
        }

        
        [PermissaoAcesso("Index", _controller)]
        [LogAcesso]
        public ActionResult Visualizar(int id)
        {
            return View("~/Views/Fiscalizacao/FichaVisita/Visualizar/Visualizar.cshtml", ConfigurarViewModelParaVisualizacao(new FichaVisitaViewModel { FichaVisita = _business.Obter(id) }));
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult Arquivar(int id)
        {
            var vm = new ArquivarFichaVisitaViewModel
            {
                FichaVisitaID = id,
                Motivos = _motivoFiscalizacaoApp.ObterSelectListItemsAtivosPorTipo(ETipoMotivoFiscalizacao.Ficha_de_Visita________Arquivamento)
            };

            return View("~/Views/Fiscalizacao/FichaVisita/_ModalArquivarFichaVisita.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult Arquivar(ArquivarFichaVisitaViewModel vm)
        {
            _business.UsuarioLogado = UsuarioLogado;
            _business.Entidade = Mapper.Map<FichaVisita>(vm);
            _business.Arquivar();

            if (!_business.EhValido) return AlertErro(_business.ObterMensagens());

            EmiteMensagem(_business.ObterMensagens());
            var consultaViewModel = new ConsultaFichaVisitaViewModel { FichaVisitaID = vm.FichaVisitaID };
            consultaBusiness.UsuarioLogado = UsuarioLogado;

            return View("~/Views/Fiscalizacao/FichaVisita/Manutencao/_ResultadoPesquisaMnt.cshtml", Pesquisar(consultaViewModel));
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult ConcluirAbaResponsavel(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _concluirFichaVisitaBusiness.ValidarConcluir(id);
            EmiteMensagem(_concluirFichaVisitaBusiness.ObterMensagens());

            if (_concluirFichaVisitaBusiness.EhValido)
            {
                _concluirFichaVisitaBusiness.Entidade = CarregarDadosVisualizar(_concluirFichaVisitaBusiness.Entidade);
                return View("~/Views/Fiscalizacao/FichaVisita/Concluir.cshtml", new FichaVisitaViewModel { FichaVisita = _concluirFichaVisitaBusiness.Entidade, AnexoViewModel = new AnexoViewModel { Anexos = _concluirFichaVisitaBusiness.Entidade.Anexos } });
            }

            // cada responsavel com alguma informação inválida possui a flag de valido e suas msgs.
            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/Responsavel.cshtml", new ResponsavelViewModel { FichaVisitaID = id, Responsaveis = _concluirFichaVisitaBusiness.Entidade.Responsaveis.ToList() });
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult Concluir(int id, int eAbasFichaVisitaAtual)
        {
            _concluirFichaVisitaBusiness.ValidarConcluir(id);
            EmiteMensagem(_concluirFichaVisitaBusiness.ObterMensagens());

            if (!_concluirFichaVisitaBusiness.EhValido)
            {
                switch (eAbasFichaVisitaAtual)
                {
                    case (int)EAbasFichaVisita.DadosProprietario:
                        return RedirectToAction("Proprietario", new { id = _concluirFichaVisitaBusiness.Entidade.FichaVisitaID });
                    case (int)EAbasFichaVisita.DadosContratante:
                        return RedirectToAction("Contratante", new { id = _concluirFichaVisitaBusiness.Entidade.FichaVisitaID });
                    case (int)EAbasFichaVisita.DadosObraServico:
                        return RedirectToAction("DadosObraServico", new { id = _concluirFichaVisitaBusiness.Entidade.FichaVisitaID });
                    case (int)EAbasFichaVisita.Anexos:
                        return RedirectToAction("Anexo", new { id = _concluirFichaVisitaBusiness.Entidade.FichaVisitaID });
                    case (int)EAbasFichaVisita.Responsavel:
                        return RedirectToAction("Responsavel", new { id = _concluirFichaVisitaBusiness.Entidade.FichaVisitaID });
                    case (int)EAbasFichaVisita.Fiscal:
                        return RedirectToAction("Fiscal", new { id = _concluirFichaVisitaBusiness.Entidade.FichaVisitaID });
                }
            }

            _concluirFichaVisitaBusiness.Entidade = CarregarDadosVisualizar(_concluirFichaVisitaBusiness.Entidade);
            return View("~/Views/Fiscalizacao/FichaVisita/Concluir.cshtml", new FichaVisitaViewModel { FichaVisita = _concluirFichaVisitaBusiness.Entidade, AnexoViewModel = new AnexoViewModel { Anexos = _concluirFichaVisitaBusiness.Entidade.Anexos } });
        }

        
        [ValidateInput(false)]
        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult Concluir(FichaVisita fichaVisita)
        {
            _concluirFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _concluirFichaVisitaBusiness.Concluir(fichaVisita.FichaVisitaID);
            EmiteMensagem(_concluirFichaVisitaBusiness.ObterMensagens());

            if (_concluirFichaVisitaBusiness.EhValido) return RedirectToAction("Index");

            return View("~/Views/Fiscalizacao/FichaVisita/Concluir.cshtml", new FichaVisitaViewModel { FichaVisita = _concluirFichaVisitaBusiness.Entidade, AnexoViewModel = new AnexoViewModel { Anexos = _concluirFichaVisitaBusiness.Entidade.Anexos } });
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult Fiscal(int id)
        {
            if (!_business.PodeEditar(id))
            {
                EmiteMensagem(_business.ObterMensagens());
                return RedirectToAction("Index");
            }

            return View("~/Views/Fiscalizacao/FichaVisita/Fiscal/Fiscal.cshtml", new FiscalViewModel { FichaVisitaID = _business.Entidade.FichaVisitaID, FiscalPessoaID = _business.Entidade.FiscalPessoaID, Fiscais = _pessoaFisicaApp.ObterPessoasAgentesFiscaisAtivosSelectList() });
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult Fiscal(FiscalViewModel viewModel)
        {
            _business.UsuarioLogado = UsuarioLogado;
            _business.SalvarFiscal(viewModel.FichaVisitaID, viewModel.FiscalPessoaID);

            if (_contratanteBusiness.EhValido)
            {
                if (viewModel.AbasMenuInserirViewModel?.EAbasFichaVisitaDestino != null)
                {
                    EmiteMensagem(_business.ObterMensagens());
                    viewModel.AbasMenuInserirViewModel.EAbasFichaVisitaAtual = EAbasFichaVisita.Fiscal;
                    viewModel.AbasMenuInserirViewModel.FichaVisitaID = viewModel.FichaVisitaID;
                    return MudarAba(viewModel.AbasMenuInserirViewModel);
                }
                if (viewModel.SalvarConcluir == ESalvarConcluir.Concluir_FV)
                    return Concluir(viewModel.FichaVisitaID, (int)EAbasFichaVisita.Fiscal);
            }

            EmiteMensagem(_business.ObterMensagens());
            viewModel.Fiscais = _pessoaFisicaApp.ObterPessoasAgentesFiscaisAtivosSelectList();

            return View("~/Views/Fiscalizacao/FichaVisita/Fiscal/Fiscal.cshtml", viewModel);
        }

        [PermissaoAcesso("Imprimir", _controller)]
        public ActionResult Imprimir(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdf", new { id })));
        }

        [PermissaoAcesso("Imprimir", _controller)]
        public ActionResult ImprimirPdf(int id)
        {
            if (!_fichaVisitaApp.ExisteRelatorioPorFichaID(id)) return null;

            var relatorioFicha = new EmitirRelatorio(_fichaVisitaApp.EmitirRelatorio(id)).ObtemRelatorioBinario();
            var relatorioComAnexos = _fichaVisitaApp.EmitirRelatorioComAnexos(relatorioFicha, id);

            if (relatorioComAnexos.RelatorioFichaComAnexos.Arquivo == null) return null;

            return File(relatorioComAnexos.RelatorioFichaComAnexos.Arquivo, "application/pdf");
        }

        [AllowAnonymous]
        public ActionResult ImprimirPorResponsavel(int id, string cpfCnpj)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPorIdEResponsavel", new { id, cpfCnpj })));
        }

        [AllowAnonymous]
        public ActionResult ImprimirPorIdEResponsavel(int id, string cpfCnpj)
        {
            var viewModel = _fichaVisitaApp.ObterParaVisualizar(id);
            if (viewModel == null) return null;

            var arquivoID = viewModel.ObterArquivoIDPdfAssinadoPorCpfCnpjDoResponsavel(cpfCnpj);

            if (arquivoID.HasValue)
                return RedirectToAction("ImpressaoImagemOuPdfPorArquivoID", "Anexo", new { arquivoID });

            if (!_fichaVisitaApp.ExisteRelatorioPorResponsavel(id, cpfCnpj)) return null;

            var relatorioFicha = new EmitirRelatorio(_fichaVisitaApp.EmitirRelatorioPorResponsavel(id, cpfCnpj)).ObtemRelatorioBinario();
            var relatorioComAnexos = _fichaVisitaApp.EmitirRelatorioComAnexos(relatorioFicha, id);
            if (relatorioComAnexos.RelatorioFichaComAnexos.Arquivo == null) return null;

            return File(relatorioComAnexos.RelatorioFichaComAnexos.Arquivo, "application/pdf");
        }

        protected void ConfiguraMunicipio(ref EnderecoFiscalizacaoViewModel enderecoFichaVisita)
        {
            if (enderecoFichaVisita.Enderecos != null && enderecoFichaVisita.Enderecos.Any(x => x.Municipio == null))
            {
                foreach (var end in enderecoFichaVisita.Enderecos.Where(end => end.MunicipioID.HasValue && end.Municipio == null))
                    end.Municipio = new MunicipioBusiness().Obter(end.MunicipioID ?? 0);
            }
        }
        private FichaVisita CarregarDadosVisualizar(FichaVisita fichaVisita)
        {
            anexoFichaVisitaBusiness.Entidade = fichaVisita;
            anexoFichaVisitaBusiness.CarregarAnexos();
            fichaVisita = anexoFichaVisitaBusiness.Entidade;

            foreach (var responsavel in fichaVisita.Responsaveis)
                foreach (var atividade in responsavel.Atividades)
                    foreach (var artAtividade in atividade.ArtsRrtsAtividadeResponsavelFichaVisita)
                    {
                        if (artAtividade.Art == null && !atividade.ResponsavelFichaVisita.EhArquiteto)
                        {
                            artAtividade.Art = atividade.ResponsavelFichaVisita.CpfCnpj.Length == 11 ?
                                _artGaleraBusiness.ObterPorNumero(artAtividade.NumeroArtRrt, atividade.ResponsavelFichaVisita.CpfCnpj)?.CopiarArt() :
                                _artGaleraBusiness.ObterPorNumeroCnpjContratada(artAtividade.NumeroArtRrt, atividade.ResponsavelFichaVisita.CpfCnpj)?.CopiarArt();

                            if (artAtividade.Art != null) artAtividade.Art.ArtID = 0;
                        }
                    }

            return fichaVisita;
        }
        private ActionResult MudarAba(AbasMenuInserirViewModel vm)
        {
            if (vm?.EAbasFichaVisitaDestino == null) return null;

            if (vm.EAbasFichaVisitaAtual == vm.EAbasFichaVisitaDestino) return null;

            var action = string.Empty;

            switch (vm.EAbasFichaVisitaDestino.Value)
            {
                case EAbasFichaVisita.DadosProprietario:
                    action = "Proprietario";
                    break;
                case EAbasFichaVisita.DadosContratante:
                    action = "Contratante";
                    break;
                case EAbasFichaVisita.DadosObraServico:
                    action = "DadosObraServico";
                    break;
                case EAbasFichaVisita.Anexos:
                    action = "Anexo";
                    break;
                case EAbasFichaVisita.Responsavel:
                    action = "Responsavel";
                    break;
                case EAbasFichaVisita.Fiscal:
                    action = "Fiscal";
                    break;
            }

            return RedirectToAction(action, new { id = vm.FichaVisitaID });
        }
        private FichaVisitaViewModel ConfigurarViewModelParaVisualizacao(FichaVisitaViewModel viewModel)
        {
            viewModel.FichaVisita = CarregarDadosVisualizar(viewModel.FichaVisita);
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.AnexoViewModel = new AnexoViewModel { UsuarioLogado = UsuarioLogado, Anexos = viewModel.FichaVisita.Anexos, ControllerRemoverAnexo = _controller, ActionRemoverAnexo = "RemoverAnexo" };
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("AutoInfracao"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
            return viewModel;
        }
    }
}