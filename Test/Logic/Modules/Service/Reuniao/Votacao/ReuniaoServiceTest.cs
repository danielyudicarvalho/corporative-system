namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Reuniao.Pauta;
    using global::Domain.Logic.Interfaces.Repository.Modules.Reuniao.Votacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Reuniao.Votacao;
    using global::Domain.Logic.Services.Reuniao.Votacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class ReuniaoServiceTest : BaseServiceTest
    {
        private readonly IReuniaoService _service;
        private readonly Mock<IReuniaoRepository> _repository;
        private readonly Mock<IReuniaoPautaRepository> _reuniaoPautaRepository;
        private readonly Mock<IAreaRepository> _areaRepository;
        private readonly Mock<IProfissionalSistemaRepository> _profissionalSistemaRepository;
        private readonly Mock<IUsuarioService> usuarioService;
        private readonly Mock<IConselheiroRepository> conselheiroRepository;

        public ReuniaoServiceTest()
        {
            _repository = new Mock<IReuniaoRepository>();
            _reuniaoPautaRepository = new Mock<IReuniaoPautaRepository>();
            _areaRepository = new Mock<IAreaRepository>();
            _profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();
            usuarioService = new Mock<IUsuarioService>();
            conselheiroRepository = new Mock<IConselheiroRepository>();

            _repository.Setup(_ => _.Inserir(It.IsAny<Reuniao>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<Reuniao>())).Returns(true);

            _service = new ReuniaoService(_repository.Object, _reuniaoPautaRepository.Object, _areaRepository.Object, _profissionalSistemaRepository.Object,usuarioService.Object,conselheiroRepository.Object);
        }
    }
}