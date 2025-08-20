namespace Test.Logic.Modules.Service.Cadastro.RenovacaoTerco
{
    using Builders.Cadastro;
    using Builders.Cadastro.RenovacaoTerco;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.RenovacaoTerco;
    using global::Domain.Logic.Services.Cadastro.RenovacaoTerco;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class OpcaoRenovacaoTercoServiceTest : BaseServiceTest
    {
        private readonly IOpcaoRenovacaoTercoService _service;
        private readonly Mock<IOpcaoProfissionalRenovacaoTercoRepository> _repository;
        private readonly Mock<IProtocoloService> _protocoloService;
        private readonly Mock<ICalendarioRenovacaoTercoRepository> _calendarioRepository;
        private readonly Mock<IEntidadeClasseCalendarioRenovacaoTercoRepository> _entidadeClasseCalendarioRenovacaoTercoRepository;
        private readonly Mock<IProfissionalTituloRenovacaoTercoRepository> _profissionalTituloRenovacaoTercoRepository;

        public OpcaoRenovacaoTercoServiceTest()
        {
            _repository = new Mock<IOpcaoProfissionalRenovacaoTercoRepository>();
            _protocoloService = new Mock<IProtocoloService>();
            _calendarioRepository = new Mock<ICalendarioRenovacaoTercoRepository>();
            _entidadeClasseCalendarioRenovacaoTercoRepository = new Mock<IEntidadeClasseCalendarioRenovacaoTercoRepository>();
            _profissionalTituloRenovacaoTercoRepository = new Mock<IProfissionalTituloRenovacaoTercoRepository>();
            _usuarioLogado.GrupoAcessoID = (int)EGrupoAcesso.EXTERNO;
            _usuarioLogado.GrupoPerfilID = EGrupoPerfil.EXTERNO;
            _usuarioLogado.PerfilID = (int)EPerfil.PROFISSIONAL_DO_SISTEMA;
            _usuarioLogado.PerfilNome = EPerfil.PROFISSIONAL_DO_SISTEMA.Descricao();

            ConfigurarMock();

            _service = new OpcaoRenovacaoTercoService(_repository.Object, _protocoloService.Object, _calendarioRepository.Object, _entidadeClasseCalendarioRenovacaoTercoRepository.Object, _profissionalTituloRenovacaoTercoRepository.Object);
        }

        private void ConfigurarMock()
        {
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComProtocoloID(10)
                .ComTipoProtocolo(ETipoProtocolo.Pessoa_Física)
                .Criar();
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(protocolo);
            _repository.Setup(_ => _.Inserir(It.IsAny<OpcaoProfissionalRenovacaoTerco>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<OpcaoProfissionalRenovacaoTerco>())).Returns(true);
        }
        private CalendarioRenovacaoTerco CalendarioValido()
        {
            return CalendarioRenovacaoTercoBuilder
                .CriarUmNovoCalendario()
                .ComSituacao(ESituacaoCalendarioRenovacaoTerco.ATIVO)
                .ComCalendarioRenovacaoTercoID(10)
                .ComDataInicio(Today.AddDays(-10))
                .ComDataFim(Today.AddDays(10))
                .ComTipoOpcao(ETipoRenovacaoTerco.OPÇÃO_DO_TÍTULO)
                .Criar();
        }
    }
}