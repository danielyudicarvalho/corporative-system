namespace Test.Logic.Modules.Service.Fiscalizacao.Auto
{
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Fiscalizacao.Auto;
    using global::Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Auto;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Auto;
    using global::Domain.Logic.Interfaces.Service.Modules.Postagem;
    using global::Domain.Logic.Services.Fiscalizacao.Auto;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class AutoInfracaoServiceTest
    {
        private readonly IAutoInfracaoService _service;
        private readonly Mock<IControlePostagemService> _controlePostagemService;
        private readonly Mock<IAutoInfracaoRepository> _repository;
        private readonly Mock<IAnexoService> anexoService;

        private readonly UsuarioLogado _usuarioLogado;
        private const string NomeBancoArquivo = "bdArqTeste";

        public AutoInfracaoServiceTest()
        {
            _repository = new Mock<IAutoInfracaoRepository>();
            _controlePostagemService = new Mock<IControlePostagemService>();
            _usuarioLogado = new UsuarioLogado { CPF = "74243246599", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 99, Nome = "Teste" };
            anexoService = new Mock<IAnexoService>();
            ConfigurarMock();

            _service = new AutoInfracaoService(_repository.Object, anexoService.Object, _controlePostagemService.Object);
        }

        private void ConfigurarMock()
        {
            _repository.Setup(_ => _.Atualizar(It.IsAny<AutoInfracao>())).Returns(true);
        }
    }
}