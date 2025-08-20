namespace Test.Logic.Modules.Service.Diaria.Reembolso
{
    using global::Domain.Logic.Entities.Diaria.Reembolso;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Diaria.Reembolso;
    using Moq;

    public partial class DiariaReembolsoServiceTest : BaseServiceTest
    {
        private readonly Mock<IDiariaSolicitacaoRepository> _repository;
        private readonly Mock<IAnexoService> _anexoService;
        private readonly Mock<IProtocoloService> _protocoloService;
        private readonly Mock<IDiariaMotivoRepository> _motivoRepository;
        private readonly Mock<IDiariaAutorizadorService> _diariaAutorizadorService;
        private readonly Mock<IDiariaReembolsoRepository> _reembolsoRepository;
        private readonly Mock<IDocumentoService> _documentoService;
        private readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdmService;
        private readonly IDiariaReembolsoService _service;
        private const string _nomeBancoArquivoAtivo = "nomeBanco";

        public DiariaReembolsoServiceTest()
        {
            _repository = new Mock<IDiariaSolicitacaoRepository>();
            _anexoService = new Mock<IAnexoService>();
            _protocoloService = new Mock<IProtocoloService>();
            _motivoRepository = new Mock<IDiariaMotivoRepository>();
            _diariaAutorizadorService = new Mock<IDiariaAutorizadorService>();
            _reembolsoRepository = new Mock<IDiariaReembolsoRepository>();
            _documentoService = new Mock<IDocumentoService>();
            _documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();

            _repository.Setup(x => x.Atualizar(It.IsAny<DiariaSolicitacao>())).Returns(true);
            _reembolsoRepository.Setup(x => x.Atualizar(It.IsAny<DiariaReembolso>())).Returns(true);

            _service = new DiariaReembolsoService(_repository.Object, _anexoService.Object, _protocoloService.Object, _motivoRepository.Object, _diariaAutorizadorService.Object, _reembolsoRepository.Object,
                _documentoService.Object, _documentoProcessoAdmService.Object);
        }
    }
}