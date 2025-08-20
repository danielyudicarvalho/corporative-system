namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Auto;
    using global::Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.DefesaRecurso;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Services.Processo.AutoInfracao;
    using Moq;

    public class BaseProcessoAIServiceTest : BaseServiceTest
    {
        protected readonly IProcessoAutoInfracaoService _service;
        protected readonly Mock<IProcessoAutoInfracaoRepository> _repository;
        protected readonly Mock<IBoletoSistemaLegadoRepository> _boletoGaleraRepository;
        protected readonly Mock<IBoletoRepository> _boletoRepository;
        protected readonly Mock<IProcessoAIConfissaoDividaParcelaRepository> _processoAIConfissaoDividaParcelaRepository;
        protected readonly Mock<IProcessoMotivoRepository> _processoMotivoRepository;
        protected readonly Mock<IProcessoAIInstanciaJulgadoraRepository> _processoAIInstanciaJulgadoraRepository;
        protected readonly Mock<IProcessoAdministrativoRepository> _processoAdministrativoRepository;
        protected readonly Mock<IDocumentoService> _documentoService;
        protected readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdmService;
        protected readonly Mock<IBoletoRetornoSistemaLegadoRepository> _boletoRetornoGaleraRepository;
        protected readonly Mock<IDefesaRecursoService> _defesaRecursoService;
        protected readonly Mock<IEnviarEmail> _enviarEmail;
        protected readonly Mock<IBoletoService> _boletoService;
        protected readonly Mock<IAutoInfracaoService> _autoInfracaoService;
        protected readonly Mock<INovoProcessoAdministrativoService> _novoProcessoAdministrativoService;
        protected readonly Mock<ITramitarProcessoAdministrativoService> _tramitarProcessoAdministrativoService;
        protected readonly Mock<IAndamentoProcessoAdministrativoService> _andamentoProcessoAdministrativoService;
        protected readonly Mock<IReceberProcessoAdministrativoService> _receberProcessoAdministrativoService;
        protected readonly Mock<IAtribuirProcessoAdministrativoService> _atribuirProcessoAdministrativoService;
        protected readonly Mock<IProfissionalSistemaRepository> _profissionalSistemaRepository;
        protected readonly Mock<IArquivarDesarquivarProcessoAdministrativoService> _arquivarDesarquivarProcessoAdministrativoService;
        protected readonly Mock<IUsuarioRepository> _usuarioRepository;
        protected readonly Mock<IMensagemPadraoService> _mensagemPadraoService;
        protected readonly Mock<IAnexoService> _anexoService;
        protected readonly Mock<IGeraTituloProcessoAIService> _geraTituloProcessoAIService;
        protected readonly Mock<IProtocoloService> _protocoloService;
        protected readonly Mock<IPessoaSimplificadaService> _pessoaSimplificadaService;
        protected readonly Mock<IPessoaRepository> _pessoaRepository;
        protected Documento _documentoAutomaticoJulgamento;
        protected readonly Mock<INotificacaoService> _notificacaoService;
        protected readonly Mock<ICalculoDataTermoInicialDividaAtivaAIService> _calculoDataTermoInicialDividaAtivaAIService;
        protected const string NomeBanco = "NomeBanco";
        protected const string EnderecoAplicacao = "EnderecoAplicacao";
        protected const string CpfCnpjInteressado = "80855713585";

        public BaseProcessoAIServiceTest()
        {
            _usuarioLogado.PessoaAreas.Add(new PessoaArea { AreaID = (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, PessoaID = 36 });

            _pessoaSimplificadaService = new Mock<IPessoaSimplificadaService>();
            _pessoaRepository = new Mock<IPessoaRepository>();

            _repository = new Mock<IProcessoAutoInfracaoRepository>();
            _boletoGaleraRepository = new Mock<IBoletoSistemaLegadoRepository>();
            _boletoRepository = new Mock<IBoletoRepository>();
            _processoAIConfissaoDividaParcelaRepository = new Mock<IProcessoAIConfissaoDividaParcelaRepository>();
            _processoMotivoRepository = new Mock<IProcessoMotivoRepository>();
            _processoAIInstanciaJulgadoraRepository = new Mock<IProcessoAIInstanciaJulgadoraRepository>();
            _processoAdministrativoRepository = new Mock<IProcessoAdministrativoRepository>();
            _documentoService = new Mock<IDocumentoService>();
            _documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();
            _boletoRetornoGaleraRepository = new Mock<IBoletoRetornoSistemaLegadoRepository>();
            _defesaRecursoService = new Mock<IDefesaRecursoService>();
            _enviarEmail = new Mock<IEnviarEmail>();
            _boletoService = new Mock<IBoletoService>();
            _autoInfracaoService = new Mock<IAutoInfracaoService>();
            _novoProcessoAdministrativoService = new Mock<INovoProcessoAdministrativoService>();
            _tramitarProcessoAdministrativoService = new Mock<ITramitarProcessoAdministrativoService>();
            _andamentoProcessoAdministrativoService = new Mock<IAndamentoProcessoAdministrativoService>();
            _atribuirProcessoAdministrativoService = new Mock<IAtribuirProcessoAdministrativoService>();
            _receberProcessoAdministrativoService = new Mock<IReceberProcessoAdministrativoService>();
            _profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();
            _anexoService = new Mock<IAnexoService>();
            _arquivarDesarquivarProcessoAdministrativoService = new Mock<IArquivarDesarquivarProcessoAdministrativoService>();
            _usuarioRepository = new Mock<IUsuarioRepository>();
            _mensagemPadraoService = new Mock<IMensagemPadraoService>();
            _geraTituloProcessoAIService = new Mock<IGeraTituloProcessoAIService>();
            _protocoloService = new Mock<IProtocoloService>();
            _notificacaoService = new Mock<INotificacaoService>();
            _calculoDataTermoInicialDividaAtivaAIService = new Mock<ICalculoDataTermoInicialDividaAtivaAIService>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _repository.Setup(_ => _.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);

            _service = new ProcessoAutoInfracaoService(_repository.Object, _processoMotivoRepository.Object, _documentoProcessoAdmService.Object, _processoAIInstanciaJulgadoraRepository.Object,
                _processoAdministrativoRepository.Object, _boletoGaleraRepository.Object, _documentoService.Object, _boletoRetornoGaleraRepository.Object, _boletoService.Object, _defesaRecursoService.Object,
                _enviarEmail.Object, _boletoRepository.Object, _autoInfracaoService.Object, _novoProcessoAdministrativoService.Object, _processoAIConfissaoDividaParcelaRepository.Object,
                _tramitarProcessoAdministrativoService.Object, _andamentoProcessoAdministrativoService.Object, _receberProcessoAdministrativoService.Object, _atribuirProcessoAdministrativoService.Object,
                _profissionalSistemaRepository.Object, _anexoService.Object, _arquivarDesarquivarProcessoAdministrativoService.Object, _usuarioRepository.Object, _mensagemPadraoService.Object,
                _geraTituloProcessoAIService.Object, _protocoloService.Object, _notificacaoService.Object, _pessoaSimplificadaService.Object, _pessoaRepository.Object, _calculoDataTermoInicialDividaAtivaAIService.Object);
        }

        protected ProcessoAdministrativo ProcessoAdministrativoTramitado(ProcessoAdministrativo processoAdministrativo, int? areaDestinoID)
        {
            processoAdministrativo.AreaAtualID = areaDestinoID ?? 0;
            processoAdministrativo.UltimaAcaoValorID = EAcaoProcessoAdministrativo.Tramitar;
            var historico = ProcessoAdmHistoricoBuilder
                .CriarUmNovoProcessoAdmHistorico()
                .ComAcao(EAcaoProcessoAdministrativo.Tramitar)
                .Criar();
            processoAdministrativo.Historicos.Add(historico);
            return processoAdministrativo;
        }
        protected ProcessoAdministrativo ProcessoAdministrativoTramitadoComAtualizacaoAndamento(ProcessoAdministrativo processoAdministrativo, int areaDestinoID, int processoMotivoID, string justificativa)
        {
            processoAdministrativo.AreaAtualID = areaDestinoID;
            processoAdministrativo.UltimaAcaoValorID = EAcaoProcessoAdministrativo.Tramitar;
            var historicoAtualizarAndamento = ProcessoAdmHistoricoBuilder
                .CriarUmNovoProcessoAdmHistorico()
                .ComAcao(EAcaoProcessoAdministrativo.Atualizar_o_Andamento)
                .ComDescricao(justificativa)
                .ComProcessoMotivoID(processoMotivoID)
                .Criar();
            processoAdministrativo.Historicos.Add(historicoAtualizarAndamento);
            var historicoTramitar = ProcessoAdmHistoricoBuilder
                .CriarUmNovoProcessoAdmHistorico()
                .ComAcao(EAcaoProcessoAdministrativo.Tramitar)
                .Criar();
            processoAdministrativo.Historicos.Add(historicoTramitar);
            return processoAdministrativo;
        }
    }
}