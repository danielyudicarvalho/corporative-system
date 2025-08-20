namespace Test.Logic.Modules.Service.Autenticacao.Usuario
{
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::Domain.Logic.Services.Autenticacao;
    using Moq;
    using NUnit.Framework;    
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;

    [TestFixture]
    public partial class UsuarioServiceTest
    {
        private readonly IUsuarioService _service;
        private readonly Mock<IUsuarioRepository> _repository;
        private readonly Mock<IPessoaFisicaRepository> _pessoaFisicaRepository;
        private readonly Mock<IGrupoAcessoPerfilRepository> _grupoAcessoPerfilRepository;
        private readonly Mock<IConfiguracaoSistemaRepository> _configuracaoSistemaRepository;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { UsuarioID = 1, CPF = "12890151719", Nome = "Usuário Logado", GrupoAcessoID = (int)EGrupoAcesso.CREA };
        private readonly Mock<IAnexoService> anexoService;
        private readonly Mock<IExpedienteRepository> expedienteRepository;
        private readonly Mock<IFeriadoRepository> feriadoRepository;


        public UsuarioServiceTest()
        {
            _repository = new Mock<IUsuarioRepository>();
            _pessoaFisicaRepository = new Mock<IPessoaFisicaRepository>();
            _grupoAcessoPerfilRepository = new Mock<IGrupoAcessoPerfilRepository>();
            _configuracaoSistemaRepository = new Mock<IConfiguracaoSistemaRepository>();
            var enviarEmail = new Mock<IEnviarEmail>();
            anexoService = new Mock<IAnexoService>();
            expedienteRepository = new Mock<IExpedienteRepository>();
            feriadoRepository = new Mock<IFeriadoRepository>();

            _repository.Setup(x => x.Inserir(It.IsAny<Usuario>())).Returns(true);
            _repository.Setup(x => x.Atualizar(It.IsAny<Usuario>())).Returns(true);

            _service = new UsuarioService(_repository.Object, _pessoaFisicaRepository.Object, _grupoAcessoPerfilRepository.Object, enviarEmail.Object, _configuracaoSistemaRepository.Object,anexoService.Object, expedienteRepository.Object,feriadoRepository.Object);
        }
    }
}