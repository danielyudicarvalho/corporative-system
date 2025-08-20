namespace Test.Logic.Modules.Service.Cadastro.Feriado
{
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Services.Cadastro;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class FeriadoServiceTest : BaseServiceTest
    {
        private readonly IFeriadoService _service;
        private readonly Mock<IFeriadoRepository> _repository;

        public FeriadoServiceTest()
        {
            _repository = new Mock<IFeriadoRepository>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<Feriado>())).Returns(true);

            _service = new FeriadoService(_repository.Object);
        }
    }
}