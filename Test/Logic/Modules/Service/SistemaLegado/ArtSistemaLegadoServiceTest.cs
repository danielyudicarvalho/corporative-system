namespace Test.Logic.Modules.Service.SistemaLegado
{
    using Builders.SistemaLegado.Empresa;
    using Builders.SistemaLegado.Profissional;
    using global::Domain.Logic.Entities.Galera;
    using global::Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using global::Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.SistemaLegado.Art;
    using global::Domain.Logic.Services.SistemaLegado.Art;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class ArtSistemaLegadoServiceTest : BaseServiceTest
    {
        private readonly IArtSistemaLegadoService _service;
        private readonly Mock<IArtSistemaLegadoRepository> _repository;
        private readonly Mock<IProfissionalSistemaLegadoRepository> _profissionalSistemaRepository;
        private readonly Mock<IEmpresaSistemaLegadoRepository> _empresaSistemaRepository;
        private readonly Mock<ITituloProfissionalSistemaLegadoRepository> _tituloProfissionalSistemaRepository;
        private readonly Mock<IArtCidadeSistemaLegadoRepository> _municipioRepository;
        private readonly Mock<IArtSistemaLegadoLogRepository> _artSistemaLegadoLogRepository;

        public ArtSistemaLegadoServiceTest()
        {
            _repository = new Mock<IArtSistemaLegadoRepository>();
            _profissionalSistemaRepository = new Mock<IProfissionalSistemaLegadoRepository>();
            _empresaSistemaRepository = new Mock<IEmpresaSistemaLegadoRepository>();
            _tituloProfissionalSistemaRepository = new Mock<ITituloProfissionalSistemaLegadoRepository>();
            _municipioRepository = new Mock<IArtCidadeSistemaLegadoRepository>();
            _artSistemaLegadoLogRepository = new Mock<IArtSistemaLegadoLogRepository>();

            _repository.Setup(_ => _.Inserir(It.IsAny<ArtSistemaLegado>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<ArtSistemaLegado>())).Returns(true);
            _artSistemaLegadoLogRepository.Setup(_ => _.Inserir(It.IsAny<ArtSistemaLegadoLog>())).Returns(true);

            _service = new ArtSistemaLegadoService(_repository.Object, _profissionalSistemaRepository.Object, _empresaSistemaRepository.Object, _tituloProfissionalSistemaRepository.Object,
                _municipioRepository.Object, _artSistemaLegadoLogRepository.Object);
        }

        private ProfissionalSistemaLegado ProfissionalSistema()
        {
            return ProfissionalSistemaLegadoBuilder
                .CriarUmNovoProfissional()
                .ComTipoProfissional("P")
                .ComNumeroRegistro("123456")
                .ComNumeroVisto("890853458039")
                .ComNome("Nome")
                .ComCPF(_usuarioLogado.CPF)
                .Criar();
        }
        private EmpresaSistemaLegado EmpresaSistema()
        {
            return EmpresaSistemaLegadoBuilder
                .CriarUmaNovaEmpresaSistema()
                .ComNumeroRegistro("123456")
                .ComNumeroVisto("890853458039")
                .ComRazaoSocial("Razão Social")
                .Criar();
        }
    }
}