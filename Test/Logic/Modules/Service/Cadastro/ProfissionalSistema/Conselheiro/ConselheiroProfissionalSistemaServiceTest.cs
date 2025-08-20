namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema.Conselheiro
{
    using Builders.Autenticacao.Usuario;
    using Builders.GestaoPessoal.Colaborador;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo;
    using global::Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Service.Modules.GestaoPessoal.Colaborador;
    using global::Domain.Logic.Services.Cadastro.PessoaFisica.ProfissionalSistema;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class ConselheiroProfissionalSistemaServiceTest : BaseServiceTest
    {
        private readonly IConselheiroProfissionalSistemaService _service;
        private readonly Mock<IProfissionalSistemaRepository> _repository;
        private readonly Mock<IColaboradorService> _colaboradorService;
        private readonly Mock<ICalendarioRenovacaoTercoRepository> _calendarioRepository;
        private readonly Mock<IConselheiroRepository> _conselheiroRepository;
        private readonly Mock<IPessoaJuridicaRepository> _pessoaJuridicaRepository;
        private readonly Mock<IMotivoRepository> _motivoRepository;
        private readonly Mock<IUsuarioService> _usuarioService;

        public ConselheiroProfissionalSistemaServiceTest()
        {
            _repository = new Mock<IProfissionalSistemaRepository>();
            _colaboradorService = new Mock<IColaboradorService>();
            _calendarioRepository = new Mock<ICalendarioRenovacaoTercoRepository>();
            _conselheiroRepository = new Mock<IConselheiroRepository>();
            _pessoaJuridicaRepository = new Mock<IPessoaJuridicaRepository>();
            _motivoRepository = new Mock<IMotivoRepository>();
            _usuarioService = new Mock<IUsuarioService>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<ProfissionalSistema>())).Returns(true);
            _conselheiroRepository.Setup(_ => _.Atualizar(It.IsAny<ProfissionalSistemaConselheiro>())).Returns(true);
            _colaboradorService.Setup(x => x.Inserir(It.IsAny<Colaborador>(), It.IsAny<UsuarioLogado>())).Returns(ColaboradorBuilder.CriarUmNovoColaborador().Criar());
            _usuarioService.Setup(x => x.NovoUsuarioPorPerfil(It.IsAny<int>(), It.IsAny<EPerfil>(), It.IsAny<UsuarioLogado>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar);

            _service = new ConselheiroProfissionalSistemaService(_repository.Object, _colaboradorService.Object, _calendarioRepository.Object, _conselheiroRepository.Object, _pessoaJuridicaRepository.Object, _motivoRepository.Object, _usuarioService.Object);
        }
    }
}