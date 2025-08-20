using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Municipio;

namespace Test.Logic.Modules.Service.Administracao.Area
{
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Services.Administracao.Area;
    using Moq;

    public abstract class BaseAreaServiceTest
    {
        protected IAreaService _service;
        protected Mock<IAreaRepository> _repository;
        protected Mock<IMunicipioRepository> _municipioRepository;
        protected Mock<IColaboradorRepository> _colaboradorRepository;
        protected UsuarioLogado _usuarioLogado;

        protected BaseAreaServiceTest()
        {
            _repository = new Mock<IAreaRepository>();
            _municipioRepository = new Mock<IMunicipioRepository>();
            _colaboradorRepository = new Mock<IColaboradorRepository>();
            _usuarioLogado = new UsuarioLogado { UsuarioID = 10 };

            _repository.Setup(_ => _.Atualizar(It.IsAny<Area>())).Returns(true);
            _repository.Setup(_ => _.Inserir(It.IsAny<Area>())).Returns(true);

            _service = new AreaService(_repository.Object, _municipioRepository.Object, _colaboradorRepository.Object);
        }
    }
}