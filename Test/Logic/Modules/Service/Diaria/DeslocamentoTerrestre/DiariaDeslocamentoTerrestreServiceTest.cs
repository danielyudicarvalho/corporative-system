namespace Test.Logic.Modules.Service.Diaria.DeslocamentoTerrestre
{
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria.DeslocamentoTerrestre;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Municipio;
    using global::Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::Domain.Logic.Services.Diaria;
    using Moq;

    public partial class DiariaDeslocamentoTerrestreServiceTest
    {
        private readonly UsuarioLogado _usuarioLogado;
        private readonly IDiariaDeslocamentoTerrestreService _service;
        private readonly Mock<IDiariaDeslocamentoTerrestreRepository> _repository;
        private readonly Mock<IMunicipioRepository> _municipioRepository;

        public DiariaDeslocamentoTerrestreServiceTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "99999999999", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
            _repository = new Mock<IDiariaDeslocamentoTerrestreRepository>();
            _municipioRepository = new Mock<IMunicipioRepository>();

            _repository.Setup(_ => _.Inserir(It.IsAny<DiariaDeslocamentoTerrestre>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<DiariaDeslocamentoTerrestre>())).Returns(true);

            _service = new DiariaDeslocamentoTerrestreService(_repository.Object, _municipioRepository.Object);
        }
    }
}