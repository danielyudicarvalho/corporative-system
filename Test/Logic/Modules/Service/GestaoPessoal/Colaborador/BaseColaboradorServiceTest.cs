namespace Test.Logic.Modules.Service.GestaoPessoal.Colaborador
{
    using global::Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
    using global::Domain.Logic.Interfaces.Service.Modules.GestaoPessoal.Colaborador;
    using global::Domain.Logic.Services.GestaoPessoal.Colaborador;
    using Moq;

    public abstract class BaseColaboradorServiceTest : BaseServiceTest
    {
        protected IColaboradorService _service;
        protected Mock<IColaboradorRepository> _repository;
        protected Mock<IPessoaFisicaRepository> _pessoaFisicaRepository;
        protected Mock<IAreaRepository> _areaRepository;
        protected Mock<ICargoRepository> _cargoRepository;

        protected BaseColaboradorServiceTest()
        {
            _repository = new Mock<IColaboradorRepository>();
            _pessoaFisicaRepository = new Mock<IPessoaFisicaRepository>();
            _areaRepository = new Mock<IAreaRepository>();
            _cargoRepository = new Mock<ICargoRepository>();

            _repository.Setup(_ => _.Inserir(It.IsAny<Colaborador>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<Colaborador>())).Returns(true);

            _service = new ColaboradorService(_repository.Object, _pessoaFisicaRepository.Object, _areaRepository.Object, _cargoRepository.Object);
        }
    }
}