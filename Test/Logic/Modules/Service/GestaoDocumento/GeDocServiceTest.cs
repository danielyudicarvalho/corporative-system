namespace Test.Logic.Modules.Service.GestaoDocumento
{
    using global::Domain.Logic.Entities.GestaoDocumento;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.GestaoDocumento;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.GestaoDocumento;
    using global::Domain.Logic.Services.GestaoDocumento;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class GeDocServiceTest : BaseServiceTest
    {
        private readonly IGeDocService _service;
        private readonly Mock<IGeDocRepository> _repository;
        private readonly Mock<IAreaRepository> _areaRepository;
        private readonly Mock<IServicoRepository> _servicoRepository;
        private readonly Mock<IAnexoService> _anexoService;
        private readonly Mock<IPerfilRepository> _perfilRepository;
        private readonly Mock<IGeDocPalavraChaveRepository> _palavraChaveRepository;

        public GeDocServiceTest()
        {
            _repository = new Mock<IGeDocRepository>();
            _areaRepository = new Mock<IAreaRepository>();
            _servicoRepository = new Mock<IServicoRepository>();
            _anexoService = new Mock<IAnexoService>();
            _palavraChaveRepository = new Mock<IGeDocPalavraChaveRepository>();
            _perfilRepository = new Mock<IPerfilRepository>();

            _repository.Setup(_ => _.Inserir(It.IsAny<GeDoc>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<GeDoc>())).Returns(true);

            _service = new GeDocService(_repository.Object, _areaRepository.Object, _servicoRepository.Object, _anexoService.Object, _perfilRepository.Object, _palavraChaveRepository.Object);
        }
    }
}