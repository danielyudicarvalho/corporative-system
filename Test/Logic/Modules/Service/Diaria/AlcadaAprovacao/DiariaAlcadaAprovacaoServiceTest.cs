namespace Test.Logic.Modules.Service.Diaria.AlcadaAprovacao
{
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::Domain.Logic.Services.Diaria;
    using Moq;

    public partial class DiariaAlcadaAprovacaoServiceTest
    {
        private readonly UsuarioLogado _usuarioLogado;
        private readonly IDiariaAlcadaAprovacaoService _service;
        private readonly Mock<IDiariaAlcadaAprovacaoRepository> _repository;
        private readonly Mock<IAreaRepository> _areaRepository;

        public DiariaAlcadaAprovacaoServiceTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "99999999999", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
            _repository = new Mock<IDiariaAlcadaAprovacaoRepository>();
            _areaRepository = new Mock<IAreaRepository>();

            _repository.Setup(_ => _.Inserir(It.IsAny<DiariaAlcadaAprovacao>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<DiariaAlcadaAprovacao>())).Returns(true);

            _service = new DiariaAlcadaAprovacaoService(_repository.Object, _areaRepository.Object);
        }
    }
}