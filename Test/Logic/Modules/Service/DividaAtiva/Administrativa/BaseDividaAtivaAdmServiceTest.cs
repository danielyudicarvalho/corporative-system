namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa
{
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public abstract class BaseDividaAtivaAdmServiceTest : BaseServiceTest
    {
        protected readonly IDividaAtivaAdmService _service;
        protected readonly Mock<IDividaAtivaRepository> _repository;
        protected readonly Mock<IDividaAtivaMemoriaCalculoService> dividaAtivaMemoriaCalculoService;
        protected readonly Mock<IArquivarDesarquivarProcessoAdministrativoService> _arquivarDesarquivarProcessoAdministrativoService;
        protected readonly Mock<IAndamentoProcessoAdministrativoService> _andamentoProcessoAdministrativoService;
        protected readonly Mock<IProcessoAutoInfracaoService> _processoAutoInfracaoService;
        protected readonly Mock<IProcessoMotivoRepository> _processoMotivoRepository;
        protected readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdministrativoService;

        protected BaseDividaAtivaAdmServiceTest()
        {
            _repository = new Mock<IDividaAtivaRepository>();
            dividaAtivaMemoriaCalculoService = new Mock<IDividaAtivaMemoriaCalculoService>();
            _arquivarDesarquivarProcessoAdministrativoService = new Mock<IArquivarDesarquivarProcessoAdministrativoService>();
            _processoMotivoRepository = new Mock<IProcessoMotivoRepository>();
            _andamentoProcessoAdministrativoService = new Mock<IAndamentoProcessoAdministrativoService>();
            _processoAutoInfracaoService = new Mock<IProcessoAutoInfracaoService>();
            _documentoProcessoAdministrativoService = new Mock<IDocumentoProcessoAdministrativoService>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<DividaAtiva>())).Returns(true);
            _repository.Setup(_ => _.Inserir(It.IsAny<DividaAtiva>())).Returns(true);

            _service = new DividaAtivaAdmService(_repository.Object, dividaAtivaMemoriaCalculoService.Object, _arquivarDesarquivarProcessoAdministrativoService.Object, _processoMotivoRepository.Object,
                _andamentoProcessoAdministrativoService.Object, _processoAutoInfracaoService.Object, _documentoProcessoAdministrativoService.Object);
        }
    }
}